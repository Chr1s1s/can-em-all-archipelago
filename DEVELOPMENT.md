# Development

Use PowerShell 7, a .NET SDK and your own Windows installation of Can ’Em All. Run the game with BepInEx IL2CPP once to generate the game-specific interop assemblies. Keep these files local. From the repository root run the following commands, replacing the path.

~~~powershell
New-Item -ItemType Directory -Force dist
./client/Build.ps1 -Loader "D:\Games\Can 'Em All" -Target "$PWD\dist\CanEmAllAP.dll"
python tests/package_world.py
~~~

The Python script checks the research data, packages only the world files and verifies the archive. It requires Python 3.10 or later. For a generation smoke test install the resulting APWorld in a test copy of Archipelago. Generate a solo world, two Can ’Em All slots and a mixed game with APQuest. Check that the first five spheres contain 57, 56, 58, 40 and 40 local locations and that Flame Thrower never appears before sphere five.

For an in-game check, use a test save and a local room. Buy Punch Damage 1 for one dollar. The child nodes should open and the balance should fall by one. Damage should only increase when Progressive Punch Damage arrives. Reconnect and verify that the effect is not applied twice. Test early Master Key purchase separately from a real game because the server may release items automatically.

## Releases

Update the BepInPlugin version for client changes or world_version in canemall/archipelago.json for generator changes. Update CHANGELOG.md and both download guides. Tag the tested commit with mod-vX.Y.Z or apworld-vX.Y.Z. Attach CanEmAllAP.dll to client releases. Attach canemall.apworld and CanEmAll.yaml to generator releases. Include SHA-256 checksums. Never package personal configs, save data, game files or generated interop assemblies.
