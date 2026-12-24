# Cosmoteer Optimisations

An optional mod that makes Cosmoteer smoother without changing the game. It works in single player and in multiplayer, including with players who don't have it.

Works with Cosmoteer **0.30.5a** and **0.30.4c**. It's a C# mod, so it needs [CosmoteerLoader](https://github.com/millfreedom/CosmoteerLoader); the normal game ignores it. The mod itself also runs on 0.30.3d, but CosmoteerLoader 2.4.4 can't start that version. [Cosmoteer Server](https://github.com/JasonP01/CosmoteerHeadless) has all of this built in and does support it.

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

- **It needs CosmoteerLoader** to start the game.
- **A save isn't finished the moment the game continues.** Writing a big one takes a few more seconds in the background, so don't close the game right after saving.
- **When you host, commands can respond slower with distant players:** about half a second during lag spikes, up from a quarter, so that the round doesn't stutter.
- **It helps most in big campaigns.** In a small round you won't notice much.
- **Big explosions still slow the game down.**
- **It only supports the game versions above.** After a Cosmoteer update it may not work until there's a new release.

## Install

You need Windows and one of the Cosmoteer versions above. The mod is started through CosmoteerLoader, a separate program that lets Cosmoteer load C# mods. You don't need to install .NET.

### 1. Get CosmoteerLoader

1. Download `CosmoteerLoader-win-x64.zip` from [its latest release](https://github.com/millfreedom/CosmoteerLoader/releases/latest).
2. Right-click the zip, choose **Extract All…** and pick a new folder for it, such as `C:\CosmoteerLoader`. Don't use your Cosmoteer folder.

### 2. Add the mod

1. Download `CosmoteerOptimisations.zip` from the [latest release](../../releases/latest).
2. Make sure Steam is running, then open `CosmoteerLoader.exe`. If Windows shows a blue "Windows protected your PC" window, click **More info → Run anyway**.
3. If it says "Game installation not found", click **Browse…** and pick your Cosmoteer folder, the one with `Data` and `Standard Mods` in it.
4. Click **Launch**. The first time, the loader's window may open again instead of the game. Click **Launch** again there.
5. On the title screen, click **MODS**, open the menu next to the red X and choose **Install Mod…**.
6. Pick `CosmoteerOptimisations.zip`. Don't extract it first.

If a second CosmoteerLoader window opens while you're picking the file, just close it. The loader does that when the game stands still for 10 seconds.

### 3. Turn it on

1. In the same **MODS** window, select **Cosmoteer Optimisations**.
2. Click **Approve mod code… → Approve code**, then **Restart Later**.
3. Click **Activate**, so the mod says **(ON)** in the list. Then click **Okay** and **Restart Now**.

To check that it works, open **MODS** and select the mod. It should show `CosmoteerOptimisations.dll` under "Loaded code".

### Playing with it

Always start the game with `CosmoteerLoader.exe`. If you start it from Steam, the game still works but the mod does nothing. To start the loader from PowerShell:

```powershell
& "C:\CosmoteerLoader\CosmoteerLoader.exe"
```

### Update or remove

- **Update:** choose **Install Mod…** again with the new zip and confirm that it should overwrite the old one. If the file is called something like `CosmoteerOptimisations (1).zip`, remove the ` (1)` first, or you get the mod twice. Then approve the code again, because the loader asks after every change.
- **Remove:** select the mod in **MODS** and click **Deactivate**. Your saves work without it.

If [Cosmoteer Server](https://github.com/JasonP01/CosmoteerHeadless) is loaded in the same game, this mod switches itself off, because the server has all of this built in.

## Build

Install the .NET 10 SDK and run this with the path to your own copy of the game:

```powershell
dotnet build -c Release -p:GameDir="C:\path\to\Cosmoteer"
```

`dist\CosmoteerOptimisations.zip` is the file for a release. Build releases against 0.30.3d: that gives a .NET 9 DLL, which runs on all supported versions.

This is an unofficial project and isn't affiliated with Walternate Realities.
