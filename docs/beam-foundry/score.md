# The Beam Foundry: score

A 65-second light show, written as a cue sheet and played by `UESample_Show_BeamFoundry.tox`. It runs silently and loops. The timing comes from a real recording that isn't part of this project.

**Tempo:** 126 BPM, 4/4. **Length:** 34 bars (1:04.76). One phrase is two bars, 3.81 seconds.

## Idea

Two warm lights hold on to each other in the middle of a storm. They are the only warm thing in the room until they flood it. The day breaks around them.

* **Glass:** the two lights, the storm around them, and the riff. Most of it is one soft cloth of light that every part of the music moves. The bright glass also lights the hall, so the people in front of it are black shapes.
* **Moving heads:** the wind. They aim through a ring in front of the windows, so 52 beams can weave a circle, open it, split it or close it into a star.
* **Ceiling bars:** the pressure from above. They come down a little for the riff and play it.
* **Waves:** a drum hit starts in the middle of the glass, reaches the lamps and runs along the ceiling.
* **People:** 98 people and one performer. They stand and watch, and are never lit from the front.

## Score

| Time | Cue | In the music | In the room |
|---|---|---|---|
| 0:00.00 | Ember | One low note | Two lights glow behind the middle panes. One pair of blue beams. |
| 0:07.62 | Rise | The low note has climbed twice | Each step of the bass adds a rung of beams. |
| 0:09.52 | Arpeggio | Fast high notes come up, very quietly | Blue beams shoot from the floor to the ceiling, one by one, from the middle to the sides. |
| 0:15.24 | Pressure | Two more steps up | A second row of beams follows, in violet. A curtain of light climbs the glass. The bars start to glow. |
| 0:20.95 | Flicker | The fast notes have reached their full level | The beams from the floor start to twinkle with the fast notes, each one for itself. It fades in over one bar. |
| 0:22.86 | Light turns | The last step, and the top end opens | The curtain turns red. The girder sways. |
| 0:25.14 | Far voice | A distant voice for four seconds | Two ribbons lean towards each other and never touch. |
| 0:30.48 | Hold | The last phrase before the break | The beams stop twinkling, lean in and meet in one point, which rises. The bars come down for the first time. Then everything goes dark for a tenth of a second. |
| 0:33.33 | Break | A drum fill | The beams go dark and travel. Rings of light open on the glass and run along the ceiling. |
| 0:34.28 | Bars alone | The bass stops. The riff is alone | The nine bars form a shallow V and play it. Below each bar that lights up, light falls down the glass. |
| 0:36.19 | Riff | The second half of the riff | A cut to red. The notes go around the rim of an eclipse, and the beams circle with them. |
| 0:38.09 | Riff answers | The riff again | Amber, the other way round. The front row joins in. |
| 0:41.91 | Riff back | Two drum hits, then the riff | A moment of darkness, then a burst: every lamp at full power, and a lamp behind every pane. It cools down from white to red. All the beams weave one circle around the eclipse, and it tightens. |
| 0:45.71 | Wind | The riff, fourth time | Violet and blue. Two woven circles turn against each other and open wide. |
| 0:47.62 | Fill | Nine drum hits | A moment of darkness, then white bursts on the drums. The harder the hit, the further it gets: soft ones light the middle, the two hardest fill the room. It stays dark between them, while the beams close into a star. |
| 0:49.52 | Storm | Bass and drums in full | The star opens into one great circle around the eye of the storm. The two lights are still there. |
| 0:52.38 | Storm alone | The last two beats of the phrase | The beams go dark and travel. The storm has the room for itself. |
| 0:53.33 | Two storms | Second phrase | Two circles of light appear at once, one in front of each side window, and close. |
| 0:57.14 | Flood | Third phrase | Dark for a tenth of a second, then red. A disc of dark, burning cloth fills the glass under an arch of beams: red on the kicks, amber on the snares. |
| 1:00.95 | Daybreak | Last phrase | Gold. The arch closes into one star on the two lights. The last three beats have no flashes. The star stays on until the end. |
| 1:04.76 | Ember | | Back to the start, with a cut. |

## Lights that move like real ones

A real moving head can't jump. A half turn takes about a second. So the show follows the same rule as a real one:

* Heads go dark for a long way. The glass and the ceiling take over while they travel.
* A head that is dark leaves **before** its cue and is in place when it lights up. `early` says how many seconds before.
* A head that is lit only moves as fast as a real one. `move` says how many seconds it takes.
* The bars hang on winches. They are slow, at most 35 centimetres a second, and they never come down more than a metre.

There is one exception: the loop. The show ends on its last picture and starts again with a cut, so the heads jump there.

## Files

| File | Content |
|---|---|
| [`cue_sheet.tsv`](cue_sheet.tsv) | What each group does and when. A copy of `table_cues` in the `.tox`. |
| [`hits.tsv`](hits.tsv) | 148 rows: bass steps, drum fills, kicks, snares, riff notes and five cuts. A copy of `table_hits`. |

The `.tox` holds its own copies, so these files are for reading and for comparing changes.

| Cue sheet column | Meaning |
|---|---|
| `seconds`, `cue` | Start time and name. **Next Cue** jumps between names. |
| `group` | `video`, `pillars`, `girder`, `rear`, `front`, `bars`, `haze` or `flash` |
| `look`, `palette`, `level` | What it does, its colour and its brightness |
| `travel` | Seconds the look takes to cross the rig, or to open. For the storm: beats per turn. For a chase: beats for one run over the wall. |
| `fade` | Seconds of crossfade from the row before, for light and colour |
| `early`, `move` | Seconds before the cue that the lights start to move, and seconds they take. A move must end before the next one starts. |
| `direction` | `1` or `-1` |
| `note` | For people only |

A row stays on until the next row of the same group. `dark` turns a group off. For `haze`, only `level` counts.

The `flash` rows put short flashes on top of everything else, in sixteenth notes. They light panes of glass, lamps and pieces of the ceiling bars:

| `look` | What flashes |
|---|---|
| `sparkle` | A few random panes and lamps |
| `chase_up` | A line on each side of the middle, from the floor to the top. `direction` -1 runs down. |
| `chase_side` | Two lines at different heights that run past each other |
| `chase_mix` | `chase_up` and `chase_side` in turn |
| `strike` | A burst on every hit of a drum fill, from the middle of the wall outwards. The `level` of the hit decides how far it gets. |

The **Flashes** parameter turns all of them up or down: 0 is off, 1 is the cue sheet, 2 is the most. At 0, the beams of the Flicker cue stay on without twinkling. You can also set it in Unreal, on the TouchEngine component of `BP_Show_BeamFoundry`. A lamp that is dark stays dark, because it may be on its way to its next place.

| Hits column | Meaning |
|---|---|
| `seconds`, `kind`, `level` | When, what and how strong. A `cut` turns every light off for a tenth of a second. |
| `height`, `place` | For riff notes: how high the note is (0 to 10), and where it is in the phrase (0 to 1) |

## Change the show

1. Open the `.tox` in TouchDesigner and turn on **Play**.
2. Edit `table_cues`. The change shows at once.
3. Use **Next Cue**, or **Position** with **Go to Position**, to check a moment. The same time always gives the same picture.
4. Save the `.tox`.

The looks and colours are tables too. The [.tox files page](../tox-files.md#the-beam-foundry) explains them.

To play it with a sound from somewhere else, start both together and correct the difference with **Trim (s)**: a positive value makes the lights earlier. To play it once, turn **Loop** off: the room ends dark.

> ⚠️ This show has flashing lights. Single panes and lamps flash up to eight times a second. Large parts of the picture flash at most 2.5 times a second, during the Fill, and at most three times a second with **Flashes** at 2. Three is the limit in the WCAG guidelines. **Fast Flashes** is off by default. When it is on, the lights go dark between the hits of a drum fill: about six flashes a second, which can trigger seizures in people with photosensitive epilepsy. Warn your audience in both cases.

## What the `.tox` controls

Everything that moves or changes during the show: the picture on the glass, every head and bar, the height of the bars, the light that falls from the windows, the haze in the beams, and the hall's work lights. The slow sway of the crowd follows its clock too.

Unreal only sets the room up when the show starts and stops: camera exposure, fog quality, floor haze, the crowd, and work lights off or on. The pedestal sends **Next Cue**, **Master** and the three solos.
