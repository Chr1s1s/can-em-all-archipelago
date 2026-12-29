# Can ’Em All × Archipelago

[Deutsche Anleitung](README.de.md) · [Downloads](https://github.com/Chr1s1s/can-em-all-archipelago/releases) · [Join a room](#join-a-room) · [Host a multiworld](#host-a-multiworld) · [Troubleshooting](#troubleshooting)

Every purchase in the research tree sends a check to your [Archipelago](https://archipelago.gg/) group. For example, buying **Punch Damage 1** opens the next nodes in your tree. Your punches get stronger when you receive **Progressive Punch Damage**, which could come from another player’s game.

A **mint-green check mark** means the effect is active. If you receive the item before buying the node, you can still buy it to send the check and open the next branch.

**251 checks · 67 item types · 5 price tiers · Windows x64 · Alpha**

| What do you want to do? | What do you need? |
| --- | --- |
| Join an existing room | [CanEmAllAP.dll](https://github.com/Chr1s1s/can-em-all-archipelago/releases/download/mod-v0.1.4/CanEmAllAP.dll) and BepInEx |
| Register a slot for a new game | [CanEmAll.yaml](https://github.com/Chr1s1s/can-em-all-archipelago/releases/download/apworld-v0.2.0/CanEmAll.yaml) with your player name |
| Generate a multiworld | [canemall.apworld](https://github.com/Chr1s1s/can-em-all-archipelago/releases/download/apworld-v0.2.0/canemall.apworld) and the YAML files for all players |

The game mod and APWorld have separate version numbers. This unofficial community project includes no game files. We tested the Windows Steam version of [Can ’Em All](https://store.steampowered.com/app/5133900/Can_Em_All/) (build 26762380) with BepInEx 6 IL2CPP build 794 and Archipelago 0.6.7 and 0.6.8.

## Join a room

### 1. Back up your save and install BepInEx

Close the game. Press **Win + R**, paste the path below and press Enter. Copy the contents to a safe place before installing the mod.

~~~text
%USERPROFILE%\AppData\LocalLow\LuisDev\Can 'Em All
~~~

In your Steam library, right-click the game and choose **Manage → Browse local files**. Download [BepInEx Unity IL2CPP for Windows x64, build 794](https://builds.bepinex.dev/projects/bepinex_be/794/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.794%2B54792c7.zip). Extract the contents of the ZIP directly into the folder containing the game executable. Skip this step if you already have a compatible installation.

### 2. Install the mod

Copy **CanEmAllAP.dll** into **BepInEx/plugins**. Create the plugins folder if needed. Check that your game folder looks like this.

~~~text
Can 'Em All/
├── Can 'Em All.exe
├── winhttp.dll
├── doorstop_config.ini
├── dotnet/
└── BepInEx/
    └── plugins/
        └── CanEmAllAP.dll
~~~

Launch the game through Steam. BepInEx generates the files it needs on the first launch, which can take a few minutes. Close the game when you reach the main menu. The mod starts disabled.

### 3. Enter your server and slot

Open **BepInEx/config/local.canemall.archipelago.cfg** in a text editor. Replace the sample port with the port shown on your room page. Set **Slot** to the exact player name in your YAML file.

~~~ini
[Session]
Enabled = true
Server = wss://archipelago.gg:12345
Slot = Dosenfabrik
Password =
~~~

- For Archipelago.gg, use **wss://** with the room’s current port. For a local server using the default port, enter **ws://127.0.0.1:38281**.
- Leave **Password** blank unless the host set a room password. The file stores it in plain text, so keep your configuration private.
- The mod detects the seed automatically. You can use the Archipelago Text Client to follow the chat and item feed, but the mod connects on its own.

### 4. Start playing

Save the file and restart the game. Wait for **AP connected** in **BepInEx/LogOutput.log** before starting a game. Choose **Continue** to resume an existing save. Open the research tree once so the mod can register all the nodes.

**Your goal is to buy the Master Key for $666,666,666.** It is available from the start. You can finish without completing the research tree. The purchase reports your victory to Archipelago. Depending on the server settings, this may release the remaining items to other players.

### Saves, updates and returning to vanilla

The mod keeps saves separate by seed and slot under **BepInEx/CanEmAllAP/**. Back up that folder before updating. Close the game and replace only **CanEmAllAP.dll** to update the mod. To play without Archipelago, close the game and set **Enabled = false**.

## Host a multiworld

1. Place **canemall.apworld** in the **custom_worlds** folder of your Archipelago installation. Leave the file intact and restart the launcher.
2. Ask each Can ’Em All player to edit **name** in **CanEmAll.yaml** and send you the file. Each slot needs a unique name. Give each file a distinct filename and collect all players’ YAML files in **Players**.
3. Generate the multiworld locally with the Archipelago Generator using the default **balanced** algorithm.
4. Upload the generated **AP_…zip** to [Host Game](https://archipelago.gg/uploads) and create a room. Share the server address, port and slot names with your players.

Updating the APWorld affects newly generated games only. Existing seeds keep their item placements.

### Research prices and spheres

The generator groups research checks by their in-game price. A sphere describes when checks become reachable in the generator’s logic. Players may reach them in a different order during a game.

| Sphere | Research cost | Checks |
| --- | ---: | ---: |
| 1 | $1–$999 | 57 |
| 2 | $1,000–$49,999 | 56 |
| 3 | $50,000–$999,999 | 58 |
| 4 | $1,000,000–$9,999,999 | 40 |
| 5 | $10,000,000 and above | 40 |

The generator uses **Bat**, **Pistol**, **Ak 47** and **Shotgun** to mark the transitions between tiers. Leave them out of starting inventory and planned placements (plando). The Flame Thrower can appear in logical sphere five or later, even when another player holds the check.

Each progressive item unlocks the next level in its series. All 21 permanent upgrades stay local.

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| The configuration file is missing | Check that winhttp.dll is beside the game executable and CanEmAllAP.dll is in BepInEx/plugins. Use the IL2CPP x64 loader. |
| The mod cannot connect | Confirm the room is active. Check the protocol, port, slot name and password. Read the latest AP messages in LogOutput.log. |
| I bought a node but the effect is missing | Buying the node sends the check. The mint check mark appears when the mod receives and activates the matching item. |
| Continue is missing | Verify your connection, seed and slot before starting a new game. If you expected a previous save, check BepInEx/CanEmAllAP/ first. |

When [reporting a bug](https://github.com/Chr1s1s/can-em-all-archipelago/issues), include your game build, mod version, APWorld version and the relevant log lines. Remove personal file paths, credentials and private room addresses. Factory sales and individual skill effects still need broader testing.

[Development and tests](DEVELOPMENT.md) · [Changelog in German](CHANGELOG.md)
