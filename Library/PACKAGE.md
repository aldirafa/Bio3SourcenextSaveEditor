# RE3.Sourcenext.SaveFile

Read and edit **Resident Evil 3: Nemesis (Sourcenext)** `.bio3` save files from .NET. One file is one save slot.

```
dotnet add package RE3.Sourcenext.SaveFile --prerelease
```

```vbnet
Imports RE3.Sourcenext.SaveFile

' Mutable model: change it in place, then save.
Dim save As New SaveGame("slot1.bio3")
save.Health = 999
save.Save()

' Immutable model: every With... call returns a new object.
Dim edited = New Immutable.SaveGame("slot1.bio3").WithHealth(200)
```

```csharp
using RE3.Sourcenext.SaveFile;

var save = new SaveGame("slot1.bio3");
save.Health = 999;
save.Save();
```

- Two models over one tested core: `RE3.Sourcenext.SaveFile.SaveGame` (mutable) and `RE3.Sourcenext.SaveFile.Immutable.SaveGame` (immutable, with `With...` methods, a good fit for F#).
- Inventories, item attributes (ammo display, colour, the M4A1 Auto/Manual toggle), health, area, outfit and more.
- No UI types and no game assets in this package.

**Back up your saves.** Edit a copy: `Save()` overwrites the file in place. The save checksum, if any, is not verified yet.

Documentation, the save format and research notes: <https://github.com/aldirafa/Bio3SourcenextSaveEditor/wiki>

Offsets and item values are based on the guide "A guide to Resident Evil 3: Nemesis hex editing" by "Shockproof" Jamo Koivisto (GameFAQs), checked and extended by testing in the game. MIT licensed.
