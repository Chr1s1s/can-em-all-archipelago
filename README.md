# Can ’Em All × Archipelago

[English installation guide](INSTALL.en.md) · [Downloads](https://github.com/Chr1s1s/can-em-all-archipelago/releases) · [Änderungen](CHANGELOG.md)

Jeder Kauf im Forschungsbaum schickt einen Check an deine [Archipelago](https://archipelago.gg/)-Gruppe. Kaufst du zum Beispiel den ersten Faustschaden, öffnest du die nächsten Knoten. Der Schaden steigt erst, wenn dein Slot das passende Item erhält. Ein **mintgrünes Häkchen** zeigt an, welche Effekte aktiv sind. Du kannst einen markierten Knoten trotzdem noch kaufen, wenn sein Check offen ist.

**251 Checks · 67 Itemtypen · 5 Preissphären · Windows x64 · Alpha**

| Was möchtest du tun? | Was brauchst du? |
| --- | --- |
| Einer bestehenden Runde beitreten | [CanEmAllAP.dll](https://github.com/Chr1s1s/can-em-all-archipelago/releases/download/mod-v0.1.4/CanEmAllAP.dll) und BepInEx |
| Einen Slot für die nächste Runde anmelden | [CanEmAll.yaml](https://github.com/Chr1s1s/can-em-all-archipelago/releases/download/apworld-v0.2.0/CanEmAll.yaml) mit deinem Spielernamen |
| Eine Multiworld generieren | [canemall.apworld](https://github.com/Chr1s1s/can-em-all-archipelago/releases/download/apworld-v0.2.0/canemall.apworld) und die YAML-Dateien aller Spieler |

Die Mod und die APWorld haben eigene Versionsnummern. Getestet mit der Windows-Steam-Version von [Can ’Em All](https://store.steampowered.com/app/5133900/Can_Em_All/) (Build 26762380), BepInEx 6 IL2CPP Build 794 und Archipelago 0.6.7 sowie 0.6.8. Dieses unabhängige Community-Projekt enthält keine Spieldateien.

## Als Spieler beitreten

### 1. Spiel sichern und BepInEx installieren

Schließe das Spiel. Sichere vor dem ersten Test den Ordner `%USERPROFILE%\AppData\LocalLow\LuisDev\Can 'Em All`. Öffne in Steam mit Rechtsklick auf das Spiel **Verwalten → Lokale Dateien durchsuchen**.

Lade [BepInEx Unity IL2CPP für Windows x64, Build 794](https://builds.bepinex.dev/projects/bepinex_be/794/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.794%2B54792c7.zip) herunter. Entpacke den Inhalt direkt neben die Spiel-EXE. Bei einer vorhandenen kompatiblen Installation kannst du diesen Schritt überspringen.

### 2. Mod einsetzen

Kopiere **CanEmAllAP.dll** nach **BepInEx/plugins**. Lege den Ordner bei Bedarf an. So sollte das Spielverzeichnis aussehen.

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

Starte das Spiel einmal über Steam und schließe es im Hauptmenü. Beim ersten Start erzeugt BepInEx die Schnittstellen zum Spiel. Das kann einige Minuten dauern. Die Mod ist anfangs ausgeschaltet.

### 3. Server und Slot eintragen

Öffne **BepInEx/config/local.canemall.archipelago.cfg** im Texteditor. Übernimm den Port von deiner Raumseite und den exakten Slotnamen aus der YAML-Datei. Hier ist ein Beispiel mit einem fiktiven Port.

~~~ini
[Session]
Enabled = true
Server = wss://archipelago.gg:12345
Slot = Dosenfabrik
Password =
~~~

- Auf Archipelago.gg verwendest du **wss://** und den aktuellen Port des Raums. Für einen lokalen Server geht beispielsweise **ws://127.0.0.1:38281**.
- Ohne Raumpasswort bleibt **Password** leer. Die Datei enthält ein eingetragenes Passwort im Klartext. Teile sie nicht öffentlich.
- Den Seed erkennt die Mod automatisch. Ein zusätzlicher Text Client ist optional.

### 4. Spielen und speichern

Starte das Spiel neu. In **BepInEx/LogOutput.log** bestätigt **AP connected** die Anmeldung. Warte vor dem Start einer Partie auf die Verbindung. Wähle bei einem bestehenden Spielstand **Fortsetzen**. Öffne den Forschungsbaum einmal, damit die Mod alle Knoten registriert.

Spielstände liegen getrennt nach Seed und Slot unter **BepInEx/CanEmAllAP/**. Sichere diesen Ordner vor Updates. Um wieder ohne Archipelago zu spielen, schließe das Spiel und setze **Enabled = false**. Für ein Mod-Update genügt es, die DLL bei geschlossenem Spiel zu ersetzen.

**Spielziel** ist der Kauf des Master Keys für 666.666.666 $. Er ist von Anfang an verfügbar. Der Kauf meldet den Sieg an Archipelago und kann je nach Servereinstellungen die restlichen Items freigeben.

## Als Host eine Multiworld erstellen

1. Kopiere **canemall.apworld** ungeöffnet in **custom_worlds** deiner Archipelago-Installation. Starte den Launcher neu.
2. Jeder Spieler bearbeitet **name** in seiner YAML-Datei. Jeder Slot braucht einen eindeutigen Namen. Sammle alle YAML-Dateien im Ordner **Players**.
3. Generiere die Welt mit dem Archipelago Generator und dem Standardalgorithmus **balanced**.
4. Lade die erzeugte **AP_…zip** auf [Host Game](https://archipelago.gg/uploads) hoch und erstelle einen Raum. Gib Host, Port und Slotnamen an die Spieler weiter.

Eine neue APWorld ändert nur neu generierte Runden. Laufende Seeds behalten ihre Verteilung.

### Preissphären

| Sphäre | Forschungskosten in $ | Checks |
| --- | ---: | ---: |
| 1 | 1 bis 999 | 57 |
| 2 | 1.000 bis 49.999 | 56 |
| 3 | 50.000 bis 999.999 | 58 |
| 4 | 1.000.000 bis 9.999.999 | 40 |
| 5 | ab 10.000.000 | 40 |

Bat, Pistol, Ak 47 und Shotgun markieren die Übergänge für den Generator. Lass sie aus Startinventar und Plando heraus. Der Flammenwerfer liegt frühestens in der fünften logischen Sphäre. Die tatsächliche Reihenfolge hängt vom Spielverlauf ab. Progressive Items schalten die nächste Stufe ihrer Reihe frei. Die 21 permanenten Upgrades bleiben lokal.

## Wenn etwas nicht klappt

| Symptom | Prüfen |
| --- | --- |
| Keine Konfigurationsdatei | Liegt winhttp.dll neben der EXE und die Mod in BepInEx/plugins? Ist es der IL2CPP-x64-Loader? |
| Keine Verbindung | Ist der Raum aktiv? Stimmen Port, Protokoll, Slotname und Passwort? Prüfe die letzten AP-Meldungen in LogOutput.log. |
| Forschung gekauft, Effekt fehlt | Der Kauf sendet den Check. Das Häkchen erscheint nach Empfang und Aktivierung des Items. |
| Fortsetzen fehlt | Prüfe zuerst Anmeldung, Seed und Slot. Beginne keine neue Partie, wenn du deinen alten Stand erwartest. |

Für [Fehlerberichte](https://github.com/Chr1s1s/can-em-all-archipelago/issues) bitte Spiel-Build, Mod-Version, APWorld-Version und die letzten relevanten Logzeilen angeben. Entferne persönliche Pfade, Zugangsdaten und private Raumadressen. Fabrikverkäufe und das Verhalten aller einzelnen Fähigkeiten sind noch nicht vollständig getestet.

[Entwicklung und Tests](DEVELOPMENT.md)
