# The Beam Foundry: score

A 65-second light show, written as a cue sheet and played by `UESample_Show_BeamFoundry.tox`. It runs silently and loops. The timing comes from a real recording that isn't part of this project.

**Tempo:** 125.71 BPM, 4/4. **Length:** 34 bars (1:04.91). One phrase is two bars, 3.82 seconds.

## Idea

Two warm lights hold on to each other in the middle of a storm. They are the only warm thing in the room until they flood it. The day breaks, and the loop returns to the first ember.

* **Glass:** the two lights, the storm around them, and the riff.
* **Moving heads:** the wind. They aim at places in the room, so 52 beams can turn around one calm centre.
* **Ceiling bars:** the pressure from above.
* **White:** drum hits, and the daybreak.

## Score

| Time | Cue | In the music | In the room |
|---|---|---|---|
| 0:00.00 | Ember | One low note | Two lights glow behind the middle panes. One pair of blue beams. |
| 0:07.64 | Rise | The low note has climbed twice | Each step of the bass adds a rung of beams. Needles stand up from the floor. |
| 0:15.27 | Pressure | Two more steps up | A curtain of light climbs the glass. The bars start to glow. |
| 0:22.91 | Light turns | The last step, and the top end opens | The curtain turns red. The girder sways, the floor rows fan. |
| 0:25.20 | Far voice | A distant voice for four seconds | Two ribbons lean towards each other and never touch. |
| 0:30.55 | Hold | The last phrase before the break | Every beam slides to one point, which rises. |
| 0:33.41 | Break | A drum fill | White hits, one third of the rig at a time. |
| 0:34.36 | Riff | The bass stops. The riff is alone | Each note is a column on the glass: left to right in time, higher for a higher note. |
| 0:38.18 | Riff answers | The riff again | The columns run the other way, in amber. |
| 0:42.00 | Single hit | Two drum hits | One white hit, then the riff in red. |
| 0:45.82 | Wind | The riff, fourth time | The dim outer beams start to turn. |
| 0:47.73 | Fill | Nine drum hits | White and ice hits. The glass goes nearly dark. |
| 0:49.64 | Storm | Bass and drums in full | All 52 heads turn around the eye. The two lights are still there. |
| 0:53.45 | Cross wind | Second phrase | Beams cross on every snare. Lightning in the glass. |
| 0:57.27 | Flood | Third phrase | The warm light takes the glass, red to gold, and the heads follow. |
| 1:01.09 | Daybreak | Last phrase | The storm turns back. Gold and white rays on every beat. |
| 1:04.91 | Ember | | Back to the start. |

## Files

| File | Content |
|---|---|
| [`cue_sheet.tsv`](cue_sheet.tsv) | What each group does and when. A copy of `table_cues` in the `.tox`. |
| [`hits.tsv`](hits.tsv) | 143 measured hits: bass steps, drum fills, kicks, snares and riff notes. A copy of `table_hits`. |

The `.tox` holds its own copies, so these files are for reading and for comparing changes.

| Cue sheet column | Meaning |
|---|---|
| `seconds`, `cue` | Start time and name. **Next Cue** jumps between names. |
| `group` | `video`, `pillars`, `girder`, `rear`, `front`, `bars` or `haze` |
| `look`, `palette`, `level` | What it does, its colour and its brightness |
| `travel` | Seconds the look takes to cross the rig, or to open. For the storm: beats per turn. |
| `fade` | Seconds of crossfade from the row before |
| `direction` | `1` or `-1` |
| `note` | For people only |

A row stays on until the next row of the same group. `dark` turns a group off. For `haze`, only `level` counts.

| Hits column | Meaning |
|---|---|
| `seconds`, `kind`, `level` | When, what and how strong. `fill_fast` hits only play with **Fast Flashes**. |
| `height`, `place` | For riff notes: how high the column stands, and where, from left to right |

## Change the show

1. Open the `.tox` in TouchDesigner and turn on **Play**.
2. Edit `table_cues`. The change shows at once.
3. Use **Next Cue**, or **Position** with **Go to Position**, to check a moment. The same time always gives the same picture.
4. Save the `.tox`.

The looks and colours are tables too. The [.tox files page](../tox-files.md#the-beam-foundry) explains them.

To play it with a sound from somewhere else, start both together and correct the difference with **Trim (s)**: a positive value makes the lights earlier. To play it once, turn **Loop** off: the room ends dark.

> ⚠️ **Fast Flashes** is off by default. The show then stays under three flashes a second. When it is on, the drum fills flash about six times a second, which can trigger seizures in people with photosensitive epilepsy. Warn your audience first.

## What the `.tox` controls

Everything that moves or changes during the show: the picture on the glass, every head and bar, the haze in the beams, and the hall's work lights.

Unreal only sets the room up when the show starts and stops: camera exposure, fog quality, and work lights off or on. The pedestal sends **Next Cue**, **Master** and the three solos.
