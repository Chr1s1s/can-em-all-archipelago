# Can ’Em All × Archipelago

[Deutsch](README.md) · [Downloads](https://github.com/Chr1s1s/can-em-all-archipelago/releases)

This unofficial Windows x64 mod turns 251 research purchases into Archipelago checks. Buying a node opens its successors. Its effect activates when you receive the matching item. A mint check mark means that the effect is active, even if you have yet to buy the node. Permanent upgrades stay local.

## Join a room

1. Close the game and back up **%USERPROFILE%\AppData\LocalLow\LuisDev\Can 'Em All**. This is alpha software tested on Steam build 26762380.
2. In Steam, right-click the game and choose **Manage → Browse local files**. Extract [BepInEx Unity IL2CPP Windows x64 build 794](https://builds.bepinex.dev/projects/bepinex_be/794/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.794%2B54792c7.zip) beside the game executable. Skip this step if you already have this loader.
3. Put [CanEmAllAP.dll](https://github.com/Chr1s1s/can-em-all-archipelago/releases/download/mod-v0.1.4/CanEmAllAP.dll) in **BepInEx/plugins**. Launch the game once and close it at the main menu. The first launch can take a few minutes.
4. Edit **BepInEx/config/local.canemall.archipelago.cfg**. Replace the sample port and slot with your room details. Your slot must match the name in your YAML.

~~~ini
[Session]
Enabled = true
Server = wss://archipelago.gg:12345
Slot = Dosenfabrik
Password =
~~~

5. Launch the game. Look for **AP connected** in **BepInEx/LogOutput.log**. Open the skill tree once to register the nodes. If you already have a save, choose Continue.

Use **ws://127.0.0.1:38281** for a local server with the default port. The seed is detected automatically. Leave the password blank for an open room. Keep your configuration private because passwords are stored in plain text.

Buy the Master Key for $666,666,666 to finish. You can buy it without completing the tree. The server may release remaining items after your goal.

## Generate a game

The host installs [canemall.apworld](https://github.com/Chr1s1s/can-em-all-archipelago/releases/download/apworld-v0.2.0/canemall.apworld) in **custom_worlds**, then restarts Archipelago. Each Can ’Em All player chooses a unique name in [CanEmAll.yaml](https://github.com/Chr1s1s/can-em-all-archipelago/releases/download/apworld-v0.2.0/CanEmAll.yaml). Place all players’ YAML files in **Players**, generate locally using **balanced**, and [upload the generated ZIP](https://archipelago.gg/uploads). Share the room address, port and slot names.

Five price tiers guide placement. Keep Bat, Pistol, Ak 47 and Shotgun out of starting inventory and plando. A new APWorld affects newly generated seeds only.

## Update or disable

Back up **BepInEx/CanEmAllAP** before updating. Saves are separate for each seed and slot. Close the game and replace only the plugin DLL. Set **Enabled = false** to return to vanilla. If Continue is missing, verify your connection and slot before starting a new game. Factory sales and individual effects still need broader testing.
