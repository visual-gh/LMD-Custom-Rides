# LMD Custom Rides

Any trail, any Daily Rides modifier, and playlists to ride for best times or as one timed speedrun. A [MelonLoader](https://github.com/LavaGang/MelonLoader) mod for Lonely Mountains: Downhill.

**Custom Rides** is a new tab in the game menu, built from the game's own screens. It has two pages: **New Ride** to set up a ride, and **Playlists** to chain them. Switch between them with F / G (LT / RT on a gamepad).

Custom rides never reach the leaderboards, challenges or unlocks, and your Mountains tab stays as you left it. Keyboard, mouse and gamepad all work.

Custom Rides is one of the LMD mods: [LMD Reloaded](https://github.com/visual-gh/LMD-Reloaded) installs them all and keeps them up to date.

[New Ride](#new-ride) · [Playlists](#playlists) · [Install](#install) · [Times](#times) · [Ride codes](#ride-codes) · [Notes](#notes)

<br>

## New Ride

![Setting up a ride and starting it](docs/newride.avif)

<table>
<tr>
<td width="33%"><img src="docs/newride.jpg" alt="New Ride on Graterhorn"></td>
<td width="33%"><img src="docs/newride-redmoor.jpg" alt="New Ride on Redmoor Peaks"></td>
<td width="33%"><img src="docs/newride-riley.jpg" alt="New Ride on Mount Riley"></td>
</tr>
</table>

Pick a trail, a bike (the Super Bike too), day or night, Normal or Free Rider, and any mix of the Daily Rides' modifiers. Press **Enter** to ride, or **T** to add the ride to a playlist.

**Explorer** is a third mode, for riding without the clock: no time on screen or at the checkpoints, none on the result screen, and no best times kept. It stays on New Ride: an Explorer ride can't go into a playlist.

Obstacle layouts and checkpoint routes are numbered from 1 to 999, and a number is the same ride on every PC. Hold Left or Right to run through them.

| Gamepad | Keyboard | |
|:---|:---|:---|
| A | Enter | Start the ride |
| X | Space | Flip a checkbox |
| Y | T | Add the ride to a playlist |

<br>

## Playlists

![Browsing the playlists and starting one](docs/playlist.avif)

<table>
<tr>
<td width="33%"><img src="docs/playlist.jpg" alt="The 16 Trails playlist"></td>
<td width="33%"><img src="docs/playlist-graterhorn.jpg" alt="The Graterhorn playlist"></td>
<td width="33%"><img src="docs/playlist-graterhorn-speedrun.jpg" alt="The Graterhorn playlist in Speedrun Mode"></td>
</tr>
</table>

Choose a playlist with Left / Right and press **Enter** to ride it. **Speedrun Mode** sets how:

- **Off:** ride by ride, with a result screen after each one to retry or go on. The page shows your **sum of best**: each ride's best time, added up.
- **On:** one timed run from trail to trail, crashes included. The page shows your **speedrun PB**, each ride's split in it, and your best splits from finished runs.

Six playlists come with the mod: all 16 trails, and one per mountain, on the Super Bike by day. Make your own with **+ New Playlist** (up to 48 rides). Ctrl+C copies a playlist to share it, Ctrl+V pastes one in.

| Gamepad | Keyboard | |
|:---|:---|:---|
| D-pad | Arrows | ← → choose a playlist, ↑ ↓ go through its rides |
| A | Enter | Ride the playlist, or the selected ride alone |
| X | C | Speedrun Mode on / off |
| Y | Space | Edit all rides, or the selected ride |
| LS | R / Z | Rename the playlist / move the selected ride |
| RS | T | Delete the playlist / remove the selected ride |

<br>

## Install

**The easy way:** [LMD Reloaded](https://github.com/visual-gh/LMD-Reloaded/releases/latest) sets up MelonLoader and every LMD mod in one go, on Windows, Linux and Steam Deck. Run it again to update.

**By hand,** on Windows:

1. Open the game folder: in Steam, right-click the game → Manage → Browse local files.
2. Download `MelonLoader.x64.zip` (0.7) from [MelonLoader's releases](https://github.com/LavaGang/MelonLoader/releases) and extract it there. Take the zip, not the installer: the installer can pick the wrong build for this game.
3. Download `LMD-Custom-Rides.dll` from this mod's [releases page](https://github.com/visual-gh/LMD-Custom-Rides/releases/latest) and put it in the `Mods` folder there (make the folder if there isn't one yet). If an older `LMDCustomRides.dll` is there, delete it.
4. Start the game. The first start takes a few minutes while MelonLoader sets itself up.

MelonLoader runs on .NET 6. If the mods don't load, install the [.NET 6 Runtime](https://dotnet.microsoft.com/download/dotnet/6.0) (x64). To remove the mod, delete `Mods\LMD-Custom-Rides.dll`: your setup, playlists and times stay in `UserData`.

**Custom Rides** is then in the top bar, next to Daily Rides.

<br>

## Times

- Every time is the game's own clock.
- A ride's best counts from any finish and follows the ride into every playlist.
- Under the clock you see your best for each section, then your difference once you pass it.
- Nothing ever deletes a time.

<br>

## Ride codes

Every ride is one line of text, in the Daily Rides' own format:

```
IS_01_A1/D/N/7/33979052/221790175527461/MB/MM/US/BAC
```

Ctrl+C on New Ride copies the ride, and Ctrl+V sets New Ride up from a code. Ctrl+C on the Daily Rides tab copies today's ride, so you can ride it again any day.

<br>

## Notes

- DLC trails need their DLC: Eldfjall Island, and the free fifth trails of each mountain.
- Your setup, playlists and times stay on your PC, in the game's `UserData` folder.
- The Super Bike's headlight stays on its handlebars (in the base game it trails them a frame behind, a jitter at night).
- With LMD Mod Menu, the tab can be switched off under Options → Mods → Custom Rides. It goes at the next start, and the switch stays on during a custom ride or playlist.

<br>

## If something's wrong

- The log is `MelonLoader\Latest.log`, and this mod's lines start with `[LMD_Custom_Rides]`. Attach them to an [issue](https://github.com/visual-gh/LMD-Custom-Rides/issues).
- If the game hangs when you quit, add `--quitfix` to its launch options in Steam.

<br>

## Building

You need the game with MelonLoader (started once) and a .NET SDK 6 or newer. `.\build.ps1` builds the mod and puts `LMD-Custom-Rides.dll` in `dist\`. The UI is a small kit of the game's own components, described in [src/LMDCustomRides/Ui/Kit/README.md](src/LMDCustomRides/Ui/Kit/README.md).

<br>

## Credits

- **Megagon Industries** for Lonely Mountains: Downhill.
- **LavaGang** for [MelonLoader](https://github.com/LavaGang/MelonLoader).

<br>

## License

MIT, see [LICENSE](LICENSE). Not affiliated with Megagon Industries.
