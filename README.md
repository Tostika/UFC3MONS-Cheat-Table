# UFC3MONS Trainer

Standalone trainer for UFC3MONS. Made by Tostika (https://github.com/Tostika).

Options: Freeze Actions, Freeze Money (with amount), Attributes (1 to 255), Max All, Set All Attributes.
Tabs: Trainer, Devs (how each option works), Settings (background, darkness, accent color).

## Build

1. Install the .NET 8 SDK (Windows).
2. Open a terminal in this folder and run:

   dotnet build -c Release

   or for a folder you can share:

   dotnet publish -c Release -r win-x64 --self-contained false

3. Run `UFC3MONS Trainer.exe` from the output folder. The Backgrounds folder has to stay next to it.

## Use

Start the game and load a career, open the trainer, tick Enable, then the options you want.
For Attributes, open the Attributes menu in game and scroll once.
If attaching fails, try running the trainer as administrator.

## Notes

Made for one build of ufc3-launcher-l1.exe. Attributes uses a fixed offset (HookOffset in Features.cs), so a new game build needs that updated.
Back up your saves before using it.
