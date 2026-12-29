# Container Colors

While the game's Highlight view shows (Alt held, or toggled on with the game's **Highlight toggles** setting, Advanced), the mod outlines the containers and usable furniture near the camera's focus, the way the
game outlines characters with Alt held, and can scale how far its own outlines reach. Pure code, no records: `ContainerColors.mod` ships empty.

## Colours

The colours below are the defaults; each kind's colour and the outlines' strength are settings ("Settings").

| Colour | What |
| --- | --- |
| Green | a container of your faction |
| Blue | a container you can take from without stealing: nobody's, a ruin's, a nomad camp's, a faction the game counts as not real, or an ally's that sets no crime |
| Red | a container whose take is a theft: another faction's, standing inside a building that someone of that faction lives in |
| Gold | your complete furniture with jobs (crafting and research benches, farms, wells, machines someone works), and training dummies |
| Yellow | a bed you would pay rent to sleep in: an inn's or a bar's public bed of a faction that is no ally |

Blue and red follow the game's own theft rule (MeitouClient `CrimeSystem.TakeIsTheft`), so a red container is one where a take starts the
steal roll and a blue one never does.

## What is outlined

- Containers: every container within range of the camera's focus, once, each colour by its own switch (**Outline your containers**,
  **Outline free containers**, **Outline containers to steal from**). A storage box that is also a machine counts as a container, and stays
  unlit when its colour is off. Your complete storage buildings (boxes, chests, shelves) in green: their items are the machine's storage, so the
  game lists them as machines, not containers. Another faction's storage buildings (another clan's) are not outlined.
- With **Outline machines** on: each of your complete player-built buildings with a job to assign (a machine someone works, a crafting or
  research bench, a farm, a well), and each training dummy. Lamps, generators, batteries and beds have no job and aren't outlined;
  nor are another faction's buildings.
- With **Outline rentable beds** on: each bed the game would charge you rent for (MeitouClient `BedSystem.Cost` above 0), outlined as the bed
  itself, not its house.
- Characters keep the game's own Alt outlines and range.
- Only what the view draws gets an outline: furniture inside a closed building seen from outside has none until the roof opens.

The range is the game's default Highlight range (1000) times **Highlight range**. Mods can't change the characters' range: it is the
player's Highlight range setting (Advanced).

## Settings

| Setting | Default | Effect |
| --- | --- | --- |
| Outline your containers | on | Alt outlines your containers and storage buildings |
| Outline free containers | on | Alt outlines the containers you can take from without stealing |
| Outline containers to steal from | on | Alt outlines the containers where a take is a theft |
| Outline machines | on | Alt outlines your machines and furniture with jobs |
| Outline rentable beds | on | Alt outlines the beds you can rent (shown only on a game that names them) |
| Highlight range | 1 | how many times the game's default Highlight range (1000) Alt reaches for the mod's outlines, 1 to 5 in steps of 0.5 |
| Outline fill | on | off: no tint inside any outline (characters, buildings, the mod's objects), only the outline; shown only where the mod can do it ("Outline fill") |
| Outline strength | 100 | the outlines' alpha in percent (`ModFrame.Outline`'s strength), 10 to 100 in steps of 5; 100 is the engine's strongest |
| **Colours**: Your containers, Free containers, Containers to steal from, Machines, Rentable beds | Green, Blue, Red, Gold, Yellow | each kind's colour: Green, Blue, Red, Gold, Yellow, White, Orange, Purple, Pink, Cyan or Custom (`OutlineColours.Named`); the beds' row only on a game that names them |
| Red amount, Green amount, Blue amount | the kind's default colour | under a kind set to Custom: its colour, each 0 to 255 in steps of 5 |

## Outline fill

The game draws every outline (hover, Highlight key, selected building, `ModFrame.Outline`) through one renderer (`HoverOutlineRenderer`),
whose shader tints the visible inside in the outline's colour. With **Outline fill** off, a Harmony prefix on its `Record` draws the frame
through a second renderer whose shader has a `discard` before the tint (`ContainerColors/OutlineFill.cs`; the text is rewritten by a prefix on
`LegacyProgram.Create` while that renderer is built), so the setting takes effect at once. Where the shader lacks the tint statement the mod
logs once and the tint stays. On a game with its own **Outline tint** setting (Advanced, MeitouClientSandbox PR 349, not yet upstream) the
mod patches nothing and hides its setting; a player who had Outline fill off gets a log line pointing to it. The tint-free copy owns only its
shader program and is rebuilt if the game's renderer moves to another device.

## Engine hooks

The floor is Meitou 0.54.0: the outlines show exactly when the game's Highlight view does (`ModFrame.Highlighting`, called directly), so the
game's **Highlight toggles** setting makes Alt a toggle for the mod's outlines and the characters' together. The rest are found by reflection
(`ContainerColors/EngineHooks.cs`), so the mod loads on any game from its floor:

- `ModFrame.Outline(string, Vector4)` outlines an object for one frame (MeitouClient docs/modding.md "Object outlines"). Without it the mod
  logs once and outlines nothing.
- `WorldSnapshot.TheftContainers` names the theft containers. Without it every other faction's container shows red.
- `WorldSnapshot.Viewer.Faction` (Meitou 0.28.0) names your own faction, which matters in a clans game, where every clan's characters are
  player characters. Without it the faction of the first player character on screen counts as yours.
- `WorldSnapshot.RentableBeds` names the beds the player's faction would rent, and `BedSpot.Piece` the object each bed is drawn as (MeitouClient
  docs/modding.md "Object outlines"; MeitouClientSandbox PR 258, not yet upstream). Without both no bed is outlined and the switch is hidden.

## Log

The first 20 times a session's Highlight view turns on each write one line to `log.txt`: the player faction, the focus, how many containers, buildings and machines the snapshot holds, how many objects were found and outlined, and the first five ids.

## What's new

Once a world runs, when the mod is newer than the version the player last saw, the shared What's new window (GutenStructure
docs/whats-new.md) lists each release since from `ContainerColors/changes.json` (newest first). Its X, Esc or a click outside it closes it and keeps
the version in the hidden setting `SeenVersion`. Each player-facing version bump adds an entry at the top.

## Languages

The mod's text is in every language Kenshi ships (GutenStructure docs/translations.md): `ContainerColors/Locale/<code>.json` holds one catalogue per
language, embedded in the assembly. `ModText.Register` gives it to the engine for the settings and other engine-drawn texts; other texts go
through `ModText.Get`/`Format` where the mod makes them. A new or changed text needs its line in all nine catalogues (the shared tests check).

