# Library API

`RE3.Sourcenext.SaveFile` is the data model behind the editor, published on NuGet (pre-release versions for now). It has no UI dependencies, contains no game assets and targets `net10.0`:

```
dotnet add package RE3.Sourcenext.SaveFile --prerelease
```

You can also add a project reference to `Library/Library.vbproj`. The folder and project are still called `Library`, but the assembly and the namespace are `RE3.Sourcenext.SaveFile`.

It has **two models with the same behaviour**. Pick the style that fits your code:

| | `RE3.Sourcenext.SaveFile` (mutable) | `RE3.Sourcenext.SaveFile.Immutable` |
| --- | --- | --- |
| Style | Set properties, then `Save()` | Every `With…` returns a **new** object |
| Inventories | Get a copy, change it, assign it back | `save.WithJillsInventory(inv => inv.WithItem(…))` |
| Good for | Simple scripts, the WPF editor | F#/functional code, undo/redo (keep the old version), testing |
| Type names | `SaveGame`, `Inventory` | `SaveGame`, `Inventory` (same names, other namespace) |

Both sit on one internal class, `SaveBuffer`, which is the only place that knows the offsets and validation. The tests run every edit through both models and compare the bytes.

> **Name clash:** both namespaces have a `SaveGame` and an `Inventory`. Import one namespace, or alias the other (`using ImmutableSave = RE3.Sourcenext.SaveFile.Immutable.SaveGame;`).

## Mutable model

### VB.NET

```vbnet
Imports RE3.Sourcenext.SaveFile

Dim save As New SaveGame("save.bio3")
save.Health = 200
save.Poisoned = False

Dim inv = save.JillsInventory          ' a detached copy
inv.SetItem(1, ItemID.Handgun, 15, ItemAttribute.AmmoDisplayGreen)
save.JillsInventory = inv              ' assign it back to apply the change

save.Save()
```

### C#

```csharp
using RE3.Sourcenext.SaveFile;

var save = new SaveGame("save.bio3");
save.Health = 200;
save.Poisoned = false;

var inv = save.JillsInventory;          // a detached copy
inv.SetItem(1, ItemID.Handgun, 15, ItemAttribute.AmmoDisplayGreen);
save.JillsInventory = inv;              // assign it back to apply the change

save.Save();
```

`JillsInventory`, `JillsItemBox`, `CarlosInventory` and `CarlosItemBox` all **return copies**. Changing the copy does nothing until you assign it back.

## Immutable model

`save` is never changed. `edited` is a new save, and `save` stays valid (handy for undo).

### VB.NET

```vbnet
Imports RE3.Sourcenext.SaveFile
Imports ImmutableSave = RE3.Sourcenext.SaveFile.Immutable.SaveGame

Dim save As New ImmutableSave("save.bio3")
Dim edited = save _
    .WithHealth(200) _
    .WithPoisoned(False) _
    .WithJillsInventory(Function(inv) inv.WithItem(1, ItemID.Handgun, 15, ItemAttribute.AmmoDisplayGreen))
edited.Save()
```

### C#

```csharp
using RE3.Sourcenext.SaveFile;
using ImmutableSave = RE3.Sourcenext.SaveFile.Immutable.SaveGame;

var save = new ImmutableSave("save.bio3");
var edited = save
    .WithHealth(200)
    .WithPoisoned(false)
    .WithJillsInventory(inv => inv.WithItem(1, ItemID.Handgun, 15, ItemAttribute.AmmoDisplayGreen));
edited.Save();
```

### F#

```fsharp
open RE3.Sourcenext.SaveFile
open RE3.Sourcenext.SaveFile.Immutable

let edited =
    SaveGame("save.bio3")
        .WithHealth(200s)
        .WithPoisoned(false)
        .WithJillsInventory(fun inv ->
            inv.WithItem(1, ItemID.Handgun, 15uy, ItemAttribute.AmmoDisplayGreen))

edited.Save()
```

F# needs literal suffixes where the .NET type is a `short` (`200s`) or `byte` (`15uy`).

### What `RE3.Sourcenext.SaveFile.Immutable` offers

- **`SaveGame`**: every property has a read-only getter and a `With…` method (`WithHealth`, `WithOutfit`, `WithJillsWeapon`, …), plus `WithXYCoordinates(x, y)`, `WithAllMapsUnlocked()`, `WithAllFilesUnlocked(jillsDiary)`, and `WithFile(file)`.
- **`Inventory`**: `inv(i)` / `inv[i]` to read, `Items` (a read-only copy), `WithItem(index, item)`, `WithItem(index, id, ammo, attribute)`, `WithItem(index, update)`, `WithoutItem(index)` and `WithItems(items)`.
- **Equality by value**: two saves (or inventories) with the same bytes are equal. The file is not compared.
- `Save()` writes the file but does not change the object.

`Item` is a value type with `WithID`, `WithAmmo` and `WithAttribute`, which return a modified copy:

```csharp
var better = item.WithAmmo(30).WithAttribute(ItemAttribute.AmmoDisplayInfiniteGreen);
```

## Item attributes and the M4A1

The attribute byte of an item is a display mode, a colour and an Auto/Manual flag ([[Save Format]] has the layout). `ItemAttribute` names the combinations, and `ItemAttributeInfo` reads and builds them, so you do not need to do bit maths:

```csharp
using RE3.Sourcenext.SaveFile;

var attr = ItemAttribute.AmmoDisplayInfiniteRed_FireModeSwitch;   // 0x17
attr.GetDisplayMode();                 // Infinite
attr.GetColor();                       // Red
attr.HasFireModeSwitch();              // true

var yellow = attr.WithColor(AmmoDisplayColor.Yellow);                                      // 0x1B
var built  = ItemAttributeInfo.Compose(AmmoDisplayMode.Percentage, AmmoDisplayColor.Blue); // 0x0E
```

The M4A1 is two item IDs (auto `0x0F`, manual `0x0E`), and the game rewrites the ID *and* the attribute when you switch mode. `Item.WithFireMode` does the same, so the two never disagree:

```csharp
var item   = new Item(ItemID.AssaultRifleAuto, 255, ItemAttribute.AmmoDisplayInfiniteRed_FireModeSwitch); // 0x17
var manual = item.WithFireMode(FireMode.Manual);   // ID 0x0E, attribute 0x13 (infinite, green)
manual.FireMode;                                   // Manual   (Nothing for any other item)
```

It throws `InvalidOperationException` for an item that is not an M4A1. Inside a save, with the immutable model:

```csharp
var edited = save.WithJillsInventory(inv => inv.WithItem(0, i => i.WithFireMode(FireMode.Manual)));
```

```fsharp
let edited =
    save.WithJillsInventory(fun inv ->
        inv.WithItem(0, fun i -> i.WithFireMode(FireMode.Manual)))
```

`Item.FireMode` says how the weapon fires (from the ID) and `Item.ToggleMode` says what the in-game button shows (from the fourth byte). They agree on saves written by the game and can differ on hand-edited ones; `WithFireMode` always sets both.

`WithFireMode` follows what was seen in the game: infinite ammo stays infinite, a count, percentage or "no display + switch flag" (`0x10`, `0x14`, `0x18`, `0x1C`) becomes a percentage, only items with the `0x10` flag have a toggle in the game (any item, not just the M4A1; attribute `0x00`–`0x0F` has none), so without it `CanSwitchFireMode` is false and `WithFireMode` throws, and with it the item **becomes an M4A1** like in the game, the colour is red for auto and green for manual, the fourth byte is set to `00` for auto and `01` for manual (the game's own idea of the current mode, so the button reads correctly), and the ammo byte is kept as-is (a handgun with `15` becomes an M4A1 showing 15%, and the game then takes 1 off the byte per 3-round trigger pull). In VB.NET the helpers are extension methods too (`attr.GetColor()`), and in F# they appear after `open RE3.Sourcenext.SaveFile`.

## Converting between the models

```csharp
using ImmutableSave = RE3.Sourcenext.SaveFile.Immutable.SaveGame;
using ImmutableInventory = RE3.Sourcenext.SaveFile.Immutable.Inventory;

var mutable  = immutableSave.ToMutable();                 // same data and file
var immutable = ImmutableSave.FromMutable(mutable);       // a snapshot: later changes to `mutable` do not affect it

var invCopy = ImmutableInventory.FromMutable(mutable.JillsInventory);
var back    = invCopy.ToMutable();
```

## Reading data

```csharp
var save = new SaveGame("save.bio3");
Console.WriteLine($"{save.Health} HP, {save.Area}, {save.Character}");

foreach (var item in save.JillsInventory.GetItems())
{
    if (item.ID == ItemID.Empty) continue;
    Console.WriteLine($"{item.ID} x{item.Ammo} ({item.Attribute})");
}
```

## Rules the library enforces

| Situation | What happens |
| --- | --- |
| Data shorter than `SaveGame.MinimumDataLength` (2,261 bytes) | `InvalidDataException` when loading |
| Health below 0 | `ArgumentOutOfRangeException` (the game treats it as dead) |
| `EpiloguesUnlocked` above 8 | `ArgumentOutOfRangeException` |
| Writing an inventory of the wrong size (10 slots for an inventory, 63 for an item box) | `ArgumentException` |
| Writing an item ID above `0x85` | `ArgumentException` (the game crashes on these) |
| A `null` argument | `ArgumentNullException` with the parameter name set |

Reading is lenient: unknown item IDs and attribute values load and are preserved byte for byte, including a non-zero fourth byte in an item.

The mutable model throws from the setter and the immutable model throws from the `With…` call.

## Helpers for UIs

- `Utils.GetAllItems()`, `GetAllAttributes()`, `GetAllJillOutfit()`, `GetAllPlayArea()` and `GetAllPlayerCharacter()` return dictionaries of enum value to display text, for combo boxes.
- `ItemImage.ItemIDToImageIndex(itemID)` gives the index of an item in a 7-column sprite atlas. The atlas picture itself is **not** part of the package (it is game art); the editor ships its own copy.

## See also

[[Save Format]] for what each property reads and writes, and [[Getting Started]] for building the project.
