Disclaimer: This project was Assisted by Claude, all outputs were human reviewed

# Cosmoteer Optimisations

An optional mod that makes Cosmoteer smoother without changing the game. It works in single player and in multiplayer, including with players who don't have it.

Tested and working with Cosmoteer **0.30.5a**, **0.30.4c** and **0.30.3d**. It's a code mod, so it needs [Cosmoteer Loader](https://github.com/JasonP01/CosmoteerLoader), which already comes with it. [Cosmoteer Server](https://github.com/JasonP01/CosmoteerHeadless) has all of this built in.

## What it does

- **Items:** thousands of moving items, like the debris of a big fight, cost less than half the simulation time they normally do, and only the ones on screen get redrawn.
- **Saving:** the game only stops while its state is copied. Compressing and writing the save happen in the background, without the "Saving" popup.
- **Hosting:** saves reach distant players faster, and the delay on commands fits everyone's connection. Only the host needs the mod for this.

| Measured on a late career save | Normal game | With the mod |
| --- | --- | --- |
| Time per simulation tick with 11,000 moving items (over 33 ms, the game slows down) | 24.7 ms | about 11 ms |
| How long a quicksave stops the game (7 MB save) | 6–9 s | 2–4 s |
| Sending a 7 MB save to a player 200 ms away | 21.5 s | about 4 s |

In multiplayer tests, a player with the mod and one without stayed in sync, including with thousands of moving items and exploding ships.

## Drawbacks

- **It needs Cosmoteer Loader**, and the game takes longer to start with a code mod on.
- **A save isn't finished the moment the game continues.** Writing a big one takes a few more seconds in the background, so don't close the game right after saving.
- **When you host, commands can respond slower with distant players:** about half a second during lag spikes, up from a quarter, so that the round doesn't stutter.
- **It helps most in big campaigns.** In a small round you won't notice much.
- **Big explosions still slow the game down.**
- **It only supports the game versions above.** After a Cosmoteer update it may not work until there's a new release.

## Install

1. Install [Cosmoteer Loader](https://github.com/JasonP01/CosmoteerLoader/releases/latest): download `CosmoteerLoaderSetup.exe` and open it. It finds the game by itself. If Windows shows a blue "Windows protected your PC" window, click **More info → Run anyway**. It shows that because the file isn't signed: signing costs money, and this is a free project.
2. Start Cosmoteer the way you always do, from Steam or a shortcut, and click **MODS** on the title screen.
3. Select **Cosmoteer Optimisations**, click **Activate**, then **Okay** and **Restart Now**.

To check that it works, select it in **MODS** again. It should say "Contains code: running".

### Update or remove

- **Update:** a newer Cosmoteer Loader brings the newest version with it. You can also download `CosmoteerOptimisations.zip` from the [latest release](../../releases/latest) and choose **Install Mod…** in the menu next to the red X of the **MODS** window. If the file is called something like `CosmoteerOptimisations (1).zip`, remove the ` (1)` first, or you get the mod twice.
- **Remove:** select it in **MODS** and click **Deactivate**, or uninstall it there. Your saves work without it.

If [Cosmoteer Server](https://github.com/JasonP01/CosmoteerHeadless) is loaded in the same game, this mod switches itself off, because the server has all of this built in.

## Build

Install the .NET 10 SDK and run this with the path to your own copy of the game:

```powershell
dotnet build -c Release -p:GameDir="C:\path\to\Cosmoteer"
```

`dist\CosmoteerOptimisations.zip` is the file for a release. GitHub builds and publishes the releases by itself when a version tag is pushed. Releases are built against 0.30.3d: that gives a .NET 9 DLL, which runs on all supported versions.

This is an unofficial project and isn't affiliated with Walternate Realities.
