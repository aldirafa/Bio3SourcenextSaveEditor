# Research Notes and Contributing

This project started as a proof of concept built from a PC-version hex guide and **one** real Sourcenext save. These notes list what is known, what is guessed, and how to help close the gaps.

## Open questions

| # | Question | What we know | Status |
| ---: | --- | --- | --- |
| 1 | **Is there a checksum?** | The sample loads and saves byte for byte, and the guide mentions "checksum fixing" for the PC save file. Nothing here recalculates a checksum, and edited saves **do load in the game** (tested), but whether the game verifies a checksum is not confirmed | **Open** |
| 2 | **M4A1 attribute and fire mode** | **Answered by experiment.** Bit `0x10` of the attribute marks a weapon with an Auto/Manual switch. Switching in the game changes the ID (`0x0F` auto ↔ `0x0E` manual), the fourth byte of the slot (`00` Auto, `01` Manual) and rewrites the attribute: red for auto (`0x17` infinite, `0x16` percentage), green for manual (`0x13`, `0x12`). See [[Save Format]] | ✅ Done, in the library as `Item.WithFireMode` |
| 3 | What is in the header (`0x0000`–`0x01FF`)? | Not parsed. The sample starts `53 43 11 01` ("SC"), which looks like a PlayStation memory-card save header | Unknown |
| 4 | What do the `SaveGameName` values mean? | `0x021B` holds a name id (warehouse, alley…); the sample has `10`. No mapping | Unknown |
| 5 | What are the room/event ids? | `Room` (`0x0250`) works together with `Area` (`0x024E`) and X/Y. The guide says `0x00`–`0x20` mostly work, with crashes and wall-walking possible. No list | Unknown |
| 6 | What unit is the time counter? | `Time` (`0x0200`) is a `UInt32`; setting it to 0 resets the clock. The sample has `0x0007763D` (489,021) | Unknown |
| 7 | What is the block at `0x0530`? | Not an item slot. Looks like `[?, weapon, sidepack, 00]`, a duplicate of `0x0535`/`0x0536`: Jill `01 05 0A 00`, Carlos `00 0F 08 00` | Observation only |
| 8 | Which other attribute values exist? | The attribute is display mode + colour + switch flag (see [[Save Format]]); yellow was missing from the PC guide and is now tested. Colour with no display mode (`0x04`, `0x08`, `0x0C`) behaves like `0x00`: nothing shown, no toggle. The flag with no mode (`0x10`, `0x14`, `0x18`, `0x1C`) shows nothing but has the toggle. Still untried: the high bits `0x20`, `0x40`, `0x80` | Open (high bits only) |
| 9 | Which is the source of truth for the M4A1 mode: the ID or the attribute colour? | **Answered by experiment.** Firing follows the **ID**, the ammo colour follows the **attribute**, and the button text and the next switch follow the **fourth byte** (`00` Auto, `01` Manual) | ✅ Done, `Item.FireMode` (ID) and `Item.ToggleMode` (fourth byte) |
| 10 | What does the `0x10` flag do on items that are not an M4A1? | **Answered by experiment.** It shows the Auto/Manual toggle on any item. Pressing it turns the item into an M4A1 of that mode, with the attribute behaviour above | ✅ Done, `Item.CanSwitchFireMode` is true for any item with the flag |
| 11 | What does the ammo byte mean in percentage mode? | **Answered by experiment.** The byte is the same in every display mode; only the display changes. Percentage is used by the M4A1 and assault rifle ammo. On the M4A1 one **manual trigger pull (a 3-round burst)** lowers the byte by 1, and in auto every 3 rounds lower it by 1. On any other weapon one trigger pull lowers it by 1. An item turned into an M4A1 by the toggle keeps its byte (a handgun with `15` becomes an M4A1 showing 15%) and follows the M4A1 rule from then on | ✅ Done |

## What has been checked

- Each offset in [[Save Format]] holds a plausible documented value in the sample save.
- Mismatch tests (ID and attribute disagreeing) and the toggle presses: fire mode follows the ID, ammo colour follows the attribute, and the button and the next switch follow the fourth byte (`00` = Auto, `01` = Manual). Verified by pressing the toggle twice on `0E FF 17 00`.
- The attribute model (display mode, colour, Auto/Manual flag) and the M4A1 mode switch were **tested in the game** by the maintainer: yellow `0x09`–`0x0B`, flag values `0x15`, `0x1B`, `0x1D`, and the results of switching mode in the game.
- Loading then saving the sample gives identical bytes, and every edit changes only its own bytes (`Library.Tests`).
- The item box is **63 slots**: the guide's "bottom end" address `0x0530` is the block in row 7, not a slot.

## What has not been checked

- Whether the game **verifies a checksum**. Edited saves load fine, but nobody has confirmed what happens to a save that was changed in a way a checksum would catch.
- Every value that the sample cannot show, for example poison `8F`, easy difficulty, or all epilogues.
- Anything on a version of the game other than Sourcenext.

## How to report a finding

An experiment is most useful when someone else can repeat it. Please include:

1. Where the save came from (a game version and how far in), ideally attached.
2. The bytes **before and after**, with offsets (a hex dump of just the changed range is enough).
3. What the game did: loaded fine, crashed, behaved differently. Say where.
4. Whether you changed more than one thing at once.

Open an issue with that, or send a pull request that updates [[Save Format]] and adds a test.

## Contributing code

### Layout

```
Library/Core/SaveBuffer.vb     internal: offsets, validation, every field. The single source of truth
Library/SaveGame.vb            mutable model: thin layer over SaveBuffer
Library/Immutable/             immutable model: thin layer over SaveBuffer
Library/DataTypes/             Item, Inventory and the enums
Library.Tests/                 xUnit tests and the sample save
Bio3SourcenextSaveEditor/      the WPF editor
```

Keep the `Library` project free of UI dependencies. Anything visual goes in the editor project.

### Adding a field

1. Add the offset constant and the property to `SaveBuffer`, with validation if the game cannot handle some values.
2. Expose it in `SaveGame` (mutable) and in `Immutable.SaveGame` (a getter and a `With…` method).
3. Add the edit to `Edits()` in `ImmutableTests.vb`. That test runs it through both models and compares the bytes.
4. Add a test in `SaveGameTests.vb` that checks it changes only its own bytes.
5. Update [[Save Format]].

### Conventions

- Offsets are the PC guide's address minus `0x2000`. Comment the guide source when you add one.
- Null checks use `ArgumentNullException.ThrowIfNull(x, NameOf(x))`. VB does not support `CallerArgumentExpression`, so the name must be passed explicitly.
- Reading is lenient (unknown values load and round trip); writing validates.
- Run `dotnet test Library.Tests` before opening a pull request.

## Maintaining this wiki

The wiki's source is the [`docs/wiki/`](https://github.com/aldirafa/Bio3SourcenextSaveEditor/tree/master/docs/wiki) folder in the repository. A workflow (`.github/workflows/wiki-sync.yml`) copies it to the GitHub wiki whenever `docs/wiki/` changes on `master`.

- **Edit the files in `docs/wiki/`**, not the pages on github.com. The sync mirrors the folder exactly, so edits made in the wiki UI are overwritten, and pages deleted from `docs/wiki/` are deleted from the wiki.
- **One-time setup:** enable *Wikis* in the repository settings and create the first page once in the GitHub UI (any content). That creates the wiki repository the workflow pushes to.
- The workflow can also be started by hand from the *Actions* tab (*Sync wiki*).

## Releasing the NuGet package

The package is `RE3.Sourcenext.SaveFile`, built from `Library/Library.vbproj` by `.github/workflows/nuget-publish.yml`. The solution also holds the WPF editor and the tests, but only the library is packed.

**One-time setup (nuget.org and GitHub)**

1. Sign in to nuget.org and note your **profile name** (not your email).
2. On nuget.org open *Trusted Publishing* and add a policy: owner `aldirafa`, repository `Bio3SourcenextSaveEditor`, workflow file `nuget-publish.yml`, environment `nuget`. The first time, the package ID does not exist yet, so create the policy for a *pending* package, or push the very first version by hand with an API key.
3. In the GitHub repository settings add a **variable** `NUGET_USER` with the profile name, and create an **environment** called `nuget` (optionally with yourself as a required reviewer, so every publish needs a click).

**Each release**

1. Make sure `master` is green: `dotnet test Library.Tests`.
2. Tag and push: `git tag v0.1.0-preview.1` then `git push origin v0.1.0-preview.1`. The tag (without the `v`) is the package version. A name like `v0.2.0` is a stable release, anything after a dash (`-preview.1`) is a pre-release.
3. The workflow tests, packs, checks that the package holds no images or save files, then pushes it. Watch it in the *Actions* tab.
4. A version can never be replaced on nuget.org. Fix mistakes with a new version, and *unlist* the bad one.

Run the workflow from the *Actions* tab (*Publish NuGet package*) for a dry run: it builds the package and attaches it to the run, and publishes nothing.

## Credits

Offsets and item values: "A guide to Resident Evil 3: Nemesis hex editing" v1.1 by "Shockproof" Jamo Koivisto ([GameFAQs](https://gamefaqs.gamespot.com/pc/431704-resident-evil-3-nemesis/faqs/36465)). Sprites by Ultimecia ([The Spriters Resource](https://www.spriters-resource.com/playstation/resi3/asset/26073/)).
