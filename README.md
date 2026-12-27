# Hit Feedback & Regen

A mod for the PC VR version of [RETUBED](https://github.com/TimBuckrue/RETUBED).
You can hear how badly you were hit, and you slowly heal during a run.

[Support LionManOfGod on Ko-fi](https://ko-fi.com/lionmanofgod) · [Download](https://github.com/LionManOfGod/RETUBED-HitFeedback/releases/latest) · [More of my RETUBED mods](https://github.com/LionManOfGod?tab=repositories&q=RETUBED)

**Unofficial mod.** It does not include the game or its assets, and it does not use the internet.

## What it changes

- **Hits you can judge by ear** — Light hits sound quieter and higher. Heavy hits sound louder and deeper.
- **Every hit is heard** — Quick follow-up hits no longer skip their hurt sound.
- **Slow healing** — You regain 1% of your maximum health each second during a facility run. Healing stops at 50% of your maximum. Change the speed (0 to 10%) and the limit (5 to 100%) on the **Health regen** page of the game's options. It never revives you, and it never takes away health above the limit.

## Turn it off

The first switch on the **Health regen** page turns the whole mod off or on. It works right away.

## Install

1. In the RETUBED launcher, make sure BepInEx mods are turned on.
2. Download the zip from [Releases](https://github.com/LionManOfGod/RETUBED-HitFeedback/releases/latest). Do not extract it.
3. Close the game, add the zip through the launcher's mod list and press **Play**.

To remove the mod, turn it off or delete it in the mod list.

Turn on **Check for updates automatically** in the launcher to get new versions there. They come from this GitHub page.

## Good to know

- Made for game build v200599 and tested with RETUBED 0.2.21.
- In [RETUBED Co-op](https://github.com/LionManOfGod/RETUBED-Coop), the host's setting heals everybody, and only the host needs this mod for that. It takes co-op 0.10.0 or later, and 0.13.0 or later for the limit. The hit sounds are each player's own.
- The volume and pitch balance could still use more headset feedback.

## Build from source

Place this folder at `ModDev/HitFeedback` inside a RETUBED installation with
BepInEx enabled, then run `./Build.ps1` in PowerShell 7. `./Test.ps1` runs the offline checks.

## License

The code is available under the [MIT License](LICENSE).
