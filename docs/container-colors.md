# Container Colors

While the Highlight key (Alt by default) is held, the mod outlines the containers and usable furniture near the camera's focus, the way the
game outlines characters with Alt held. Pure code, no records: `ContainerColors.mod` ships empty.

## Colours

| Colour | What |
| --- | --- |
| Green | a container of your faction |
| Blue | a container you can take from without stealing: nobody's, a ruin's, a nomad camp's, a faction the game counts as not real, or an ally's that sets no crime |
| Red | a container whose take is a theft: another faction's, standing inside a building that someone of that faction lives in |
| Gold | your complete furniture with jobs (crafting and research benches, farms, wells, machines someone works), and training dummies |

Blue and red follow the game's own theft rule (MeitouClient `CrimeSystem.TakeIsTheft`), so a red container is one where a take starts the
steal roll and a blue one never does.

## What is outlined

- Every container within **Outline range** of the camera's focus, once. A storage box that is also a machine counts as a container.
- Your complete storage buildings (boxes, chests, shelves) in green: their items are the machine's storage, so the game lists them as machines, not containers.
- With **Outline furniture** on: each of your complete player-built buildings with a job to assign (a machine someone works, a crafting or
  research bench, a farm, a well), and each training dummy. Lamps, generators, batteries and beds have no job and aren't outlined.
- Only what the view draws gets an outline: furniture inside a closed building seen from outside has none until the roof opens.

## Settings

| Setting | Default | Effect |
| --- | --- | --- |
| Container colours | on | Alt outlines containers at all |
| Outline furniture | on | furniture with jobs in gold too |
| Outline range | 1000 | how far from the middle of the view, 200 to 3000 |

## Engine hooks

Found by reflection (`ContainerColors/EngineHooks.cs`), so the mod loads on any game from its floor:

- `ModFrame.Outline(string, Vector4)` outlines an object for one frame (MeitouClient docs/modding.md "Object outlines"). Without it the mod
  logs once and outlines nothing.
- `WorldSnapshot.TheftContainers` names the theft containers. Without it every other faction's container shows red.

Both come from MeitouClientSandbox PR 202, not yet upstream.

## Log

The first 20 Alt presses of a session each write one line to `log.txt`: the player faction, the focus, how many containers, buildings and machines the snapshot holds, how many objects were found and outlined, and the first five ids.

## What's new

Once a world runs, when the mod is newer than the version the player last saw, the shared What's new window (GutenStructure
docs/whats-new.md) lists each release since from `ContainerColors/changes.json` (newest first). Its X, Esc or a click outside it closes it and keeps
the version in the hidden setting `SeenVersion`. Each player-facing version bump adds an entry at the top.
