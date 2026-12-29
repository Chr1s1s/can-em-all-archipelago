using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace CanEmAllAP;

public sealed class Client {
    public const int Base = 51339000;
    readonly Action<string> log;
    readonly string slot, password;
    string seed, save;
    readonly Func<string,string> selectSave;
    readonly Uri server;
    public volatile int[] Effects = Array.Empty<int>();
    public volatile bool Connected;
    public Client(string url, string slot, string seed, string password, string save, Action<string> log, Func<string,string> selectSave=null) {
        this.selectSave=selectSave;
        server = new Uri(url);
        this.slot=slot; this.seed=seed; this.password=password; this.save=save; this.log=log;
    }
    public async Task Run(CancellationToken token) {
        while (!token.IsCancellationRequested) {
            try { await Session(token); }
            catch(Exception e) { log("AP: "+e.GetBaseException().Message); }
            finally { Connected=false; }
            await Task.Delay(5000,token);
        }
    }
    static async Task<JsonDocument> Read(ClientWebSocket ws,CancellationToken token) {
        using var buffer = new MemoryStream();
        var data=new byte[16384];
        while(true) {
            var result=await ws.ReceiveAsync(new ArraySegment<byte>(data),token);
            if(result.MessageType==WebSocketMessageType.Close) throw new IOException("Disconnected");
            buffer.Write(data,0,result.Count);
            if(buffer.Length>8388608) throw new IOException("Packet too large");
            if(result.EndOfMessage) return JsonDocument.Parse(buffer.ToArray());
        }
    }
    async Task Session(CancellationToken token) {
        using var ws=new ClientWebSocket();
        await ws.ConnectAsync(server,token);
        Task Send(object packet) => ws.SendAsync(new ArraySegment<byte>(JsonSerializer.SerializeToUtf8Bytes(new object[]{packet})),WebSocketMessageType.Text,true,token);
        var groups=new Dictionary<int,int[]>();
        var received=new List<int>();
        var sent=new HashSet<int>();
        string roomSeed=null;
        bool ready=false,goal=false;
        var pending=Read(ws,token);
        while(true) {
            token.ThrowIfCancellationRequested();
            if(await Task.WhenAny(pending,Task.Delay(1000,token))==pending) {
                using var doc=await pending;
                foreach(var msg in doc.RootElement.EnumerateArray()) {
                    switch(msg.GetProperty("cmd").GetString()) {
                    case "RoomInfo":
                        var actual=msg.GetProperty("seed_name").GetString();
                        if(string.IsNullOrWhiteSpace(actual)) throw new Exception("Server supplied no seed name");
                        roomSeed=actual;
                        if(!string.IsNullOrEmpty(seed) && actual!=seed) throw new Exception("Wrong seed. Server: "+actual);
                        await Send(new {cmd="Connect",game="Can 'Em All",name=slot,password,
                            uuid=Guid.NewGuid().ToString(),tags=new[]{"AP"},items_handling=7,slot_data=true,
                            version=new {@class="Version",major=0,minor=6,build=8}});
                        break;
                    case "ConnectionRefused": throw new Exception(msg.GetProperty("errors").ToString());
                    case "Connected":
                        var sd=msg.GetProperty("slot_data");
                        if(sd.GetProperty("schema").GetInt32()!=1 || sd.GetProperty("build").GetInt32()!=26762380)
                            throw new Exception("Wrong APWorld");
                        foreach(var p in sd.GetProperty("groups").EnumerateObject())
                            groups.Add(int.Parse(p.Name),p.Value.Deserialize<int[]>());
                        if(!groups.Values.SelectMany(a=>a).OrderBy(i=>i).SequenceEqual(Enumerable.Range(2,272).Where(IsResearch)))
                            throw new Exception("Invalid research table");
                        foreach(var c in msg.GetProperty("checked_locations").EnumerateArray()) sent.Add(c.GetInt32());
                        if(string.IsNullOrEmpty(roomSeed)) throw new Exception("Missing RoomInfo");
                        if(string.IsNullOrEmpty(seed)) {
                            if(selectSave!=null) save=selectSave(roomSeed);
                            seed=roomSeed;
                            log("AP seed detected: "+seed);
                        }
                        Connected=ready=true; log("AP connected: "+slot);
                        break;
                    case "ReceivedItems":
                        if(!ready) throw new Exception("No slot data");
                        int start=msg.GetProperty("index").GetInt32();
                        if(start>received.Count) { await Send(new {cmd="Sync"}); break; }
                        received.RemoveRange(start,received.Count-start);
                        foreach(var item in msg.GetProperty("items").EnumerateArray())
                            received.Add(item.ValueKind==JsonValueKind.Array?item[0].GetInt32():item.GetProperty("item").GetInt32());
                        Effects=received.GroupBy(i=>i).Where(g=>groups.ContainsKey(g.Key))
                            .SelectMany(g=>groups[g.Key].Take(g.Count())).OrderBy(i=>i).ToArray();
                        log("AP research received: "+Effects.Length);
                        break;
                    }
                }
                pending=Read(ws,token);
            }
            if(!ready || !File.Exists(save)) continue;
            int[] bought;
            try {
                using var data=JsonDocument.Parse(File.ReadAllBytes(save));
                bought=data.RootElement.GetProperty("unlockedSkills").Deserialize<int[]>() ?? Array.Empty<int>();
            } catch(IOException) {continue;} catch(JsonException) {continue;}
            var checks=bought.Where(IsResearch).Select(i=>Base+i).Distinct().Except(sent).ToArray();
            if(checks.Length>0) {
                await Send(new {cmd="LocationChecks",locations=checks});
                sent.UnionWith(checks); log("AP checks sent: "+checks.Length);
            }
            if(!goal && bought.Contains(1)) {
                await Send(new {cmd="StatusUpdate",status=30}); goal=true; log("AP goal sent");
            }
        }
    }
    public static bool IsResearch(int id) => id>=2 && id<=231 || id>=253 && id<=273;
}
