Imports RE3.Sourcenext.SaveFile

''' <summary>
''' The attribute byte is display mode (bits 0-1) + colour (bits 2-3) + Auto/Manual switch (bit 4).
''' Values marked "observed" were found by experiment in the game.
''' </summary>
Public Class ItemAttributeTests
    Private Shared Function AllNamed() As ItemAttribute()
        Return [Enum].GetValues(Of ItemAttribute)()
    End Function

    <Fact>
    Public Sub EveryNamedValue_DecodesAndRecomposesToItself()
        For Each a In AllNamed()
            Dim again = Compose(a.GetDisplayMode(), a.GetColor(), a.HasFireModeSwitch())
            Assert.True(a = again, $"{a} (0x{CByte(a):X2}) did not round trip: got 0x{CByte(again):X2}.")
        Next
    End Sub

    <Fact>
    Public Sub NamedValues_Are25_AndAllDescriptionsDiffer()
        Assert.Equal(25, AllNamed().Length)
        Dim d = Utils.GetAllAttributes()
        Assert.Equal(25, d.Count)
        Assert.Equal(25, d.Values.Distinct().Count())
    End Sub

    <Theory>
    <InlineData(CByte(&H1), AmmoDisplayMode.Count, AmmoDisplayColor.Green, False)>
    <InlineData(CByte(&H7), AmmoDisplayMode.Infinite, AmmoDisplayColor.Red, False)>
    <InlineData(CByte(&H9), AmmoDisplayMode.Count, AmmoDisplayColor.Yellow, False)>
    <InlineData(CByte(&HA), AmmoDisplayMode.Percentage, AmmoDisplayColor.Yellow, False)>
    <InlineData(CByte(&HB), AmmoDisplayMode.Infinite, AmmoDisplayColor.Yellow, False)>
    <InlineData(CByte(&HE), AmmoDisplayMode.Percentage, AmmoDisplayColor.Blue, False)>
    <InlineData(CByte(&H12), AmmoDisplayMode.Percentage, AmmoDisplayColor.Green, True)>
    <InlineData(CByte(&H13), AmmoDisplayMode.Infinite, AmmoDisplayColor.Green, True)>
    <InlineData(CByte(&H16), AmmoDisplayMode.Percentage, AmmoDisplayColor.Red, True)>
    <InlineData(CByte(&H17), AmmoDisplayMode.Infinite, AmmoDisplayColor.Red, True)>
    Public Sub ObservedValues_Decode(value As Byte, mode As AmmoDisplayMode, color As AmmoDisplayColor, [switch] As Boolean)
        Dim a = CType(value, ItemAttribute)
        Assert.Equal(mode, a.GetDisplayMode())
        Assert.Equal(color, a.GetColor())
        Assert.Equal([switch], a.HasFireModeSwitch())
        Assert.Equal(a, Compose(mode, color, [switch]))
    End Sub

    <Fact>
    Public Sub With_Methods_KeepTheOtherBits()
        Dim a = ItemAttribute.AmmoDisplayInfiniteRed_FireModeSwitch ' 0x17
        Assert.Equal(CByte(&H13), CByte(a.WithColor(AmmoDisplayColor.Green)))
        Assert.Equal(CByte(&H16), CByte(a.WithDisplayMode(AmmoDisplayMode.Percentage)))
        Assert.Equal(CByte(&H7), CByte(a.WithFireModeSwitch(False)))
        Assert.Equal(CByte(&H1B), CByte(a.WithColor(AmmoDisplayColor.Yellow)))
        ' bits the model does not know about are left alone
        Assert.Equal(CByte(&H83), CByte(CType(&H83, ItemAttribute).WithColor(AmmoDisplayColor.Green)))
        Assert.Equal(CByte(&H87), CByte(CType(&H83, ItemAttribute).WithColor(AmmoDisplayColor.Red)))
    End Sub

    ' ---- Item.WithFireMode ----

    Private Shared Function M4(id As ItemID, attr As Byte, Optional ammo As Byte = &HFF) As Item
        Return New Item(id, ammo, CType(attr, ItemAttribute))
    End Function

    ' Observed in game: infinite stays infinite, colour red = auto / green = manual.
    ' Observed in game: a count or percentage becomes a percentage (0x1D, 0x15).
    ' The last two rows follow the same pattern but were not observed separately.
    <Theory>
    <InlineData(CByte(&H17), FireMode.Manual, CByte(&H13))>
    <InlineData(CByte(&H13), FireMode.Auto, CByte(&H17))>
    <InlineData(CByte(&H17), FireMode.Auto, CByte(&H17))>
    <InlineData(CByte(&H1D), FireMode.Auto, CByte(&H16))>
    <InlineData(CByte(&H1D), FireMode.Manual, CByte(&H12))>
    <InlineData(CByte(&H15), FireMode.Auto, CByte(&H16))>
    <InlineData(CByte(&H15), FireMode.Manual, CByte(&H12))>
    <InlineData(CByte(&H1B), FireMode.Manual, CByte(&H13))>
    <InlineData(CByte(&H12), FireMode.Auto, CByte(&H16))>
    Public Sub WithFireMode_RewritesAttributeLikeTheGame(before As Byte, mode As FireMode, after As Byte)
        Dim item = M4(ItemID.AssaultRifleAuto, before).WithFireMode(mode)
        Assert.Equal(CByte(after), CByte(item.Attribute))
        Assert.Equal(If(mode = FireMode.Auto, ItemID.AssaultRifleAuto, ItemID.AssaultRifleManual), item.ID)
        Assert.Equal(mode, item.FireMode)
    End Sub

    ' Every value 0x00-0x1F, observed in game (0x00-0x0F have no toggle, 0x10-0x1F have one).
    ' 0x00-0x0F: the game shows no Auto/Manual toggle (-1 = cannot switch), even on an M4A1 ID.
    ' Infinite family stays infinite (auto 0x17, manual 0x13); everything else, including "no display" with
    ' the 0x10 flag, becomes a percentage (auto 0x16, manual 0x12).
    ' Columns: before, after switching to Auto, after switching to Manual.
    <Fact>
    Public Sub WithFireMode_AllValues_00_To_1F()
        Dim table(,) As Integer = {
            {&H00, -1, -1},
            {&H01, -1, -1},
            {&H02, -1, -1},
            {&H03, -1, -1},
            {&H04, -1, -1},
            {&H05, -1, -1},
            {&H06, -1, -1},
            {&H07, -1, -1},
            {&H08, -1, -1},
            {&H09, -1, -1},
            {&H0A, -1, -1},
            {&H0B, -1, -1},
            {&H0C, -1, -1},
            {&H0D, -1, -1},
            {&H0E, -1, -1},
            {&H0F, -1, -1},
            {&H10, &H16, &H12},
            {&H11, &H16, &H12},
            {&H12, &H16, &H12},
            {&H13, &H17, &H13},
            {&H14, &H16, &H12},
            {&H15, &H16, &H12},
            {&H16, &H16, &H12},
            {&H17, &H17, &H13},
            {&H18, &H16, &H12},
            {&H19, &H16, &H12},
            {&H1A, &H16, &H12},
            {&H1B, &H17, &H13},
            {&H1C, &H16, &H12},
            {&H1D, &H16, &H12},
            {&H1E, &H16, &H12},
            {&H1F, &H17, &H13}
        }
        For i = 0 To table.GetLength(0) - 1
            Dim before = CByte(table(i, 0))
            For Each startId In {ItemID.AssaultRifleAuto, ItemID.AssaultRifleManual}
                Dim item = M4(startId, before)
                If table(i, 1) < 0 Then
                    Assert.False(item.CanSwitchFireMode)
                    Assert.Throws(Of InvalidOperationException)(Function() item.WithFireMode(FireMode.Auto))
                    Continue For
                End If
                Dim auto = item.WithFireMode(FireMode.Auto)
                Dim manual = item.WithFireMode(FireMode.Manual)
                Assert.True(CByte(table(i, 1)) = CByte(auto.Attribute), $"0x{before:X2} -> auto: expected 0x{table(i, 1):X2}, got 0x{CByte(auto.Attribute):X2}")
                Assert.True(CByte(table(i, 2)) = CByte(manual.Attribute), $"0x{before:X2} -> manual: expected 0x{table(i, 2):X2}, got 0x{CByte(manual.Attribute):X2}")
                Assert.Equal(ItemID.AssaultRifleAuto, auto.ID)
                Assert.Equal(ItemID.AssaultRifleManual, manual.ID)
                Assert.Equal(FireMode.Auto, auto.ToggleMode)
                Assert.Equal(FireMode.Manual, manual.ToggleMode)
                Assert.Equal(CByte(&H0), auto.FourthByte)
                Assert.Equal(CByte(&H1), manual.FourthByte)
            Next
        Next
    End Sub

    <Fact>
    Public Sub WithFireMode_KeepsAmmo_AndDoesNotChangeTheOriginal()
        Dim original = M4(ItemID.AssaultRifleAuto, &H17, &H64)
        Dim manual = original.WithFireMode(FireMode.Manual)
        Assert.Equal(CByte(&H64), manual.Ammo)
        Assert.Equal(ItemID.AssaultRifleAuto, original.ID)
        Assert.Equal(CByte(&H17), CByte(original.Attribute))
    End Sub

    ' Observed in game: slot 0E FF 17 00 (button "Auto") -> press -> 0E FF 13 01 (button "Manual") -> press -> 0F FF 17 00.
    <Fact>
    Public Sub WithFireMode_MatchesTwoObservedTogglePresses()
        Dim slot = New Item(New Byte() {&HE, &HFF, &H17, &H0})
        Dim first = slot.WithFireMode(FireMode.Manual)
        Assert.Equal(New Byte() {&HE, &HFF, &H13, &H1}, first.ToBytes())
        Assert.Equal(New Byte() {&HF, &HFF, &H17, &H0}, first.WithFireMode(FireMode.Auto).ToBytes())
    End Sub

    <Fact>
    Public Sub ToggleMode_ReadsTheFourthByte_AndCanDifferFromFireMode()
        Dim consistent = New Item(New Byte() {&HF, &HFF, &H17, &H0})
        Assert.Equal(FireMode.Auto, consistent.FireMode)
        Assert.Equal(FireMode.Auto, consistent.ToggleMode)
        Assert.Equal(FireMode.Manual, New Item(New Byte() {&HE, &HFF, &H13, &H1}).ToggleMode)

        ' Hand-edited: fires auto (ID) but the button says "Manual" (fourth byte).
        Dim mixed = New Item(New Byte() {&HF, &HFF, &H17, &H1})
        Assert.Equal(FireMode.Auto, mixed.FireMode)
        Assert.Equal(FireMode.Manual, mixed.ToggleMode)

        ' No toggle: no flag, or a strange fourth byte. Any item with the flag has one.
        Assert.Null(New Item(New Byte() {&HF, &HFF, &H7, &H1}).ToggleMode)
        Assert.Null(New Item(New Byte() {&HF, &HFF, &H17, &H5}).ToggleMode)
        Assert.Equal(FireMode.Auto, New Item(New Byte() {&H3, &H10, &H17, &H0}).ToggleMode)
        Assert.Null(New Item(New Byte() {&H3, &H10, &H7, &H0}).ToggleMode)
    End Sub

    <Fact>
    Public Sub WithFireMode_RoundTripsAutoManualAuto()
        Dim start = M4(ItemID.AssaultRifleAuto, &H17)
        Assert.Equal(start.ToBytes(), start.WithFireMode(FireMode.Manual).WithFireMode(FireMode.Auto).ToBytes())
    End Sub

    ' Observed in game: the 0x10 flag shows the toggle on any item, and pressing it turns the item into an M4A1.
    <Fact>
    Public Sub WithFireMode_OnOtherItemsWithTheFlag_TurnsThemIntoAnM4A1()
        Dim handgun = New Item(ItemID.Handgun, 15, ItemAttribute.AmmoDisplayInfiniteRed_FireModeSwitch)
        Assert.Null(handgun.FireMode)
        Assert.True(handgun.CanSwitchFireMode)
        Dim manual = handgun.WithFireMode(FireMode.Manual)
        Assert.Equal(New Byte() {&HE, 15, &H13, &H1}, manual.ToBytes())
    End Sub

    <Fact>
    Public Sub WithFireMode_WithoutTheFlag_Throws()
        Dim handgun = New Item(ItemID.Handgun, 15, ItemAttribute.AmmoDisplayGreen)
        Assert.False(handgun.CanSwitchFireMode)
        Assert.Throws(Of InvalidOperationException)(Function() handgun.WithFireMode(FireMode.Auto))
    End Sub

    <Fact>
    Public Sub WithFireMode_WorksInsideAnImmutableInventoryChain()
        Dim sample = New RE3.Sourcenext.SaveFile.Immutable.SaveGame(System.IO.Path.Combine(AppContext.BaseDirectory, "TestData", "sample.bio3"))
        Dim edited = sample.WithJillsInventory(Function(inv) inv.WithItem(0, Function(i) i.WithFireMode(FireMode.Manual)))
        Assert.Equal(ItemID.AssaultRifleManual, edited.JillsInventory(0).ID)
        Assert.Equal(CByte(&H13), CByte(edited.JillsInventory(0).Attribute))
        Assert.Equal(ItemID.AssaultRifleAuto, sample.JillsInventory(0).ID)
    End Sub
End Class
