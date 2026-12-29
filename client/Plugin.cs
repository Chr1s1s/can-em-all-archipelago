extern alias game;

using System;
using U=game::UnityEngine;
using UI=game::UnityEngine.UI;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;

namespace CanEmAllAP;

[BepInPlugin("local.canemall.archipelago","Can Em All AP","0.1.4")]
public sealed class Plugin : BasePlugin {
    static readonly Dictionary<int,object> skills=new();
    static readonly HashSet<int> active=new();
    static volatile string path;
    static string pendingPath;
    static bool menuUpdated;
    static Client client;
    static Action<string> info;
    static bool granting, loading, ready;
    static MethodInfo apply;
    static long next;
    static object Get(object obj,string field) => AccessTools.Property(obj.GetType(),field).GetValue(obj);
    static void Flag(object obj,bool value) => AccessTools.Property(obj.GetType(),"isPurchased").SetValue(obj,value);
    static int Id(object obj) => Convert.ToInt32(Get(obj,"skillId"));
    public override void Load() {
        var enabled=Config.Bind("Session","Enabled",false,"Enable only on a backed-up test installation.").Value;
        var url=Config.Bind("Session","Server","ws://127.0.0.1:38281","Archipelago WebSocket URI").Value;
        var slot=Config.Bind("Session","Slot","Dosenfabrik","Exact player name").Value;
        var password=Config.Bind("Session","Password","","Room password").Value;
        if(!enabled || string.IsNullOrWhiteSpace(slot)) {
            Log.LogWarning("AP disabled. Configure session before testing."); return;
        }
        info=s=>Log.LogInfo(s);
        var root=Path.Combine(Paths.BepInExRootPath,"CanEmAllAP");
        pendingPath=Path.Combine(root,"pending-"+Guid.NewGuid().ToString("N"),"save.sav");
        string SelectSave(string seed) {
            var key=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(seed+"\0"+slot)));
            var dir=Path.Combine(root,key);
            Directory.CreateDirectory(dir);
            path=Path.Combine(dir,"save.sav");
            info("AP save: "+path);
            return path;
        }
        client=new Client(url,slot,null,password,null,info,SelectSave);
        var asm=Assembly.Load("Assembly-CSharp");
        Type T(string name)=>asm.GetTypes().Single(t=>t.Name==name && (t.Namespace==null || t.Namespace=="Il2Cpp"));
        var h=new Harmony("local.canemall.archipelago");
        HarmonyMethod Patch(string s)=>s==null?null:new HarmonyMethod(typeof(Plugin),s);
        void Hook(Type t,string name,string pre,string post) {
            var method=AccessTools.DeclaredMethod(t,name) ?? throw new MissingMethodException(t.Name,name);
            h.Patch(method,Patch(pre),Patch(post));
        }
        var skill=T("Skill");
        apply=AccessTools.DeclaredMethod(skill,"ApplySkill");
        var save=T("SaveManager");
        if(AccessTools.DeclaredMethod(save,"get_SavePath").ReturnType!=typeof(string))
            throw new Exception("Unsupported save path type");
        Hook(save,"get_SavePath",nameof(SavePath),null);
        try {
            Hook(T("Menu"),"NewGame",nameof(CanStart),null);
            Hook(T("Menu"),"ContinueGame",nameof(CanStart),null);
            Hook(save,"Update",null,nameof(RefreshMenu));
            Hook(T("SkillNode"),"Awake",null,nameof(Register));
            Hook(T("SkillTreeView"),"ApplySave",nameof(BeforeLoad),nameof(AfterLoad));
            Hook(T("GameManager"),"Update",null,nameof(Tick));
            foreach(var t in asm.GetTypes().Where(t=>t.IsSubclassOf(skill) &&
                AccessTools.DeclaredMethod(t,"ApplySkill")!=null))
                Hook(t,"ApplySkill",nameof(Filter),null);
            Hook(T("SkillNode"),"OnClick",nameof(Buy),nameof(SaveGoal));
            Hook(T("SkillNode"),"OnPointerClick",nameof(Pointer),null);
            Hook(T("SkillTreeView"),"CanUnlockMasterKey",nameof(AllowKey),null);
            ready=true;
            info("Waiting for AP room and slot validation");
            _=Task.Run(()=>client.Run(CancellationToken.None));
        } catch(Exception e) {
            ready=false;
            Log.LogError(e);
        }
    }
    static void SaveGoal(game::SkillNode __instance) {
        if(!ready || loading || (int)__instance.skill.skillId!=1 || !__instance.skill.isPurchased) return;
        var manager=game::SaveManager.Instance;
        if(manager.CurrentSaveData.unlockedSkills.Contains(__instance.skill.skillId)) manager.Save();
    }
    static bool AllowKey(ref bool __result) {
        if(!ready) return true;
        __result=true; return false;
    }
    static readonly Dictionary<int,game::SkillNode> nodes=new();
    static readonly Dictionary<int,U.GameObject> badges=new();
    static UI.Image Part(U.Transform parent,string name,float x,float y,float width,float height,float angle,U.Color color) {
        var obj=new U.GameObject(name);
        var img=obj.AddComponent<UI.Image>();
        img.raycastTarget=false;
        img.color=color;
        var rt=img.rectTransform;
        rt.SetParent(parent,false);
        rt.anchorMin=rt.anchorMax=rt.pivot=new U.Vector2(.5f,.5f);
        rt.sizeDelta=new U.Vector2(width,height);
        rt.anchoredPosition=new U.Vector2(x,y);
        rt.localRotation=U.Quaternion.Euler(0,0,angle);
        return img;
    }
    static void Mark(int id,game::SkillNode node) {
        if(badges.TryGetValue(id,out var old) && old!=null) {
            if(!old.activeSelf) old.SetActive(true);
            return;
        }
        var rt=node.background.rectTransform;
        float unit=U.Mathf.Max(1f,rt.rect.width/100f);
        var edge=Part(node.transform,"AP Active",0,0,32*unit,32*unit,0,new U.Color(.04f,.09f,.14f,1));
        var pos=rt.localPosition;
        edge.rectTransform.localPosition=new U.Vector3(pos.x+33*unit,pos.y+33*unit,0);
        var fill=Part(edge.transform,"Mint",0,0,26*unit,26*unit,0,new U.Color(.12f,1f,.64f,1));
        var ink=new U.Color(.03f,.12f,.15f,1);
        Part(fill.transform,"Tick", -5*unit,-2*unit,10*unit,4*unit,-45,ink);
        Part(fill.transform,"Tick", 3*unit,0,17*unit,4*unit,48,ink);
        badges[id]=edge.gameObject;
        info("AP marker "+id+" size "+edge.rectTransform.rect.width);
    }
    static void Paint() {
        var gm=game::GameManager.Instance;
        if(gm==null || gm.skillTreeView==null || !gm.skillTreeView.gameObject.activeInHierarchy) return;
        var key=gm.skillTreeView.masterKeyNode;
        if(key!=null && !key.gameObject.activeSelf) key.gameObject.SetActive(true);
        foreach(var id in active)
            if(nodes.TryGetValue(id,out var n) && n!=null) Mark(id,n);
    }
    static bool Buy(game::SkillNode __instance) {
        var node=__instance;
        var skill=node.skill;
        if(!ready || !Client.IsResearch((int)skill.skillId)) return true;
        if(loading || !node.gameObject.activeInHierarchy || node.IsLocked || node.IsDemoLocked ||
            skill.isPurchased || !node.AreRequirementsMet() || !node.skillTreeView.IsNodeAvailable(node)) return false;
        var manager=game::SaveManager.Instance;
        var data=manager.CurrentSaveData;
        if(data==null || data.money<skill.price || data.unlockedSkills.Contains(skill.skillId)) return false;
        var wallet=game::MoneyManager.Instance;
        if(wallet==null || wallet.Money<skill.price) return false;
        long remaining=wallet.Money-skill.price;
        wallet.SetMoney(remaining);
        data.money=remaining;
        info("Research balance "+wallet.Money+" (price "+skill.price+")");
        data.unlockedSkills.Add(skill.skillId);
        skill.isPurchased=true;
        manager.Save();
        info("Purchased research "+skill.skillId);
        node.skillTreeView.NodePurchased(node);
        node.skillTreeView.RefreshNodeLockStates();
        return false;
    }
    static bool Pointer(game::SkillNode __instance, game::UnityEngine.EventSystems.PointerEventData __0) {
        if(!ready || !Client.IsResearch((int)__instance.skill.skillId)) return true;
        if(__0.button==game::UnityEngine.EventSystems.PointerEventData.InputButton.Left && !__0.dragging)
            Buy(__instance);
        return false;
    }
    static bool CanStart() {
        if(path!=null) return true;
        info("Waiting for AP login. Check server, slot and password.");
        return false;
    }
    static void RefreshMenu() {
        if(menuUpdated || path==null) return;
        var menu=game::Menu.Instance;
        if(menu==null || menu.continueGameButton==null) return;
        menu.continueGameButton.SetActive(File.Exists(path));
        menuUpdated=true;
    }
    static bool SavePath(ref string __result) { __result=path??pendingPath; return false; }
    static void Register(Il2CppObjectBase __instance) {
        var s=Get(__instance,"skill");
        if(s!=null) nodes[Id(s)]=__instance.Cast<game::SkillNode>();
        if(s!=null && Client.IsResearch(Id(s))) skills[Id(s)]=s;
    }
    static void BeforeLoad() { loading=true; active.Clear(); foreach(var b in badges.Values) if(b!=null) b.SetActive(false); }
    static void AfterLoad() { loading=false; next=0; }
    static bool Filter(Il2CppObjectBase __instance) {
        if(!ready || granting || !Client.IsResearch(Id(__instance))) return true;
        // The native purchase keeps its cost, graph state and save entry.
        Flag(__instance,true);
        return false;
    }
    static void Tick() {
        if(!ready || loading || Environment.TickCount64<next) return;
        next=Environment.TickCount64+250;
        int budget=12;
        foreach(var id in client.Effects) {
            if(active.Contains(id) || !skills.TryGetValue(id,out var s)) continue;
            if(budget--<=0) break;
            bool bought=(bool)Get(s,"isPurchased");
            try {
                granting=true;
                Flag(s,false);
                if(id==254 || id==257) {
                    var robot=((game::Skill)s).Cast<game::UnlockRobotSkill>().robotCleaner;
                    info("AP robot "+id+" present "+(robot!=null));
                    if(robot==null) continue;
                    robot.gameObject.SetActive(true);
                } else if(id==264 || id==265) {
                    var turret=((game::Skill)s).Cast<game::UnlockTurretSkill>().turret;
                    if(turret==null) continue;
                    turret.gameObject.SetActive(true);
                } else apply.Invoke(s,null);
                active.Add(id);
                info("Applied AP research "+Get(s,"skillId"));
            } catch(Exception ex) {
                info("Grant failed. Pausing AP effects: "+ex);
                ready=false; return;
            } finally { granting=false; Flag(s,bought); }
        }
        try { Paint(); } catch(Exception e) {info("AP display: "+e);}

    }
}
