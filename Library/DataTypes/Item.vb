Imports System.ComponentModel

''' <summary>
''' Defines an item with its ID, ammo count, and attribute.
''' </summary>
Public Structure Item
    ' 4 bytes
    ''' <summary>
    ''' The ID of the item.
    ''' </summary>
    <Description("The ID of the item.")>
    Public ID As ItemID
    ''' <summary>
    ''' The ammo count of the item.
    ''' </summary>
    <Description("The ammo count of the item.")>
    Public Ammo As Byte
    ''' <summary>
    ''' The attribute of the item.
    ''' </summary>
    <Description("The attribute of the item.")>
    Public Attribute As ItemAttribute
    ''' <summary>
    ''' The fourth byte. Usually 0x00. On an M4A1 with the 0x10 attribute flag it is the toggle's own idea of the current mode:
    ''' 0x00 = Auto (the button reads "Auto"), 0x01 = Manual (see <see cref="WithFireMode"/>).
    ''' </summary>
    <Description("The fourth byte, usually 0x00.")>
    Public FourthByte As Byte

    ''' <summary>
    ''' Initializes a new instance of the Item structure.
    ''' </summary>
    ''' <param name="id">The ID of the item.</param>
    ''' <param name="ammo">The ammo count of the item.</param>
    ''' <param name="attribute">The attribute of the item.</param>
    <Description("Initializes a new instance of the Item structure.")>
    Public Sub New(id As ItemID, ammo As Byte, attribute As ItemAttribute)
        Me.ID = id
        Me.Ammo = ammo
        Me.Attribute = attribute
        Me.FourthByte = &H0
    End Sub

    ''' <summary>
    ''' Initializes a new instance of the Item structure from a byte array.
    ''' </summary>
    ''' <param name="bytes">The byte array representing the item.</param>
    ''' <exception cref="InvalidCastException">Thrown when the byte array is not exactly 4 bytes long.</exception>
    ''' <remarks>
    ''' The fourth byte is kept as-is, even when it is not 0x00, so that loading and saving a
    ''' save file never alters bytes the editor does not understand.
    ''' </remarks>
    <Description("Initializes a new instance of the Item structure from a byte array.")>
    Public Sub New(bytes As Byte())
        ArgumentNullException.ThrowIfNull(bytes, NameOf(bytes))
        If bytes.Length <> 4 Then
            Throw New InvalidCastException($"Byte array for Item must be exactly 4 bytes long. Current bytes data: {BitConverter.ToString(bytes)}.")
        End If

        ID = bytes(0)
        Ammo = bytes(1)
        Attribute = bytes(2)
        FourthByte = bytes(3)
    End Sub

    ''' <summary>
    ''' Converts the Item structure to a byte array.
    ''' </summary>
    ''' <returns>A byte array representing the item.</returns>
    ''' <remarks>The byte array length will always be 4 bytes.</remarks>
    <Description("Converts the Item structure to a byte array.")>
    Public Function ToBytes() As Byte()
        Return New Byte() {CByte(ID), Ammo, CByte(Attribute), FourthByte}
    End Function

    ''' <summary>
    ''' Returns a copy of this item with a different <see cref="ID"/>. This item is not changed.
    ''' </summary>
    Public Function WithID(newId As ItemID) As Item
        Dim copy = Me
        copy.ID = newId
        Return copy
    End Function

    ''' <summary>
    ''' Returns a copy of this item with a different <see cref="Ammo"/>. This item is not changed.
    ''' </summary>
    Public Function WithAmmo(newAmmo As Byte) As Item
        Dim copy = Me
        copy.Ammo = newAmmo
        Return copy
    End Function

    ''' <summary>
    ''' Returns a copy of this item with a different <see cref="Attribute"/>. This item is not changed.
    ''' </summary>
    Public Function WithAttribute(newAttribute As ItemAttribute) As Item
        Dim copy = Me
        copy.Attribute = newAttribute
        Return copy
    End Function

    ''' <summary>
    ''' Gets the fire mode of an M4A1, or <c>Nothing</c> for any other item.
    ''' </summary>
    ''' <remarks>
    ''' Read from the item ID (<see cref="ItemID.AssaultRifleAuto"/> / <see cref="ItemID.AssaultRifleManual"/>).
    ''' The game also changes the attribute colour when the mode is switched, see <see cref="WithFireMode"/>.
    ''' </remarks>
    <Description("Gets the fire mode of an M4A1, or Nothing for other items.")>
    Public ReadOnly Property FireMode As FireMode?
        Get
            Select Case ID
                Case ItemID.AssaultRifleAuto : Return RE3.Sourcenext.SaveFile.FireMode.Auto
                Case ItemID.AssaultRifleManual : Return RE3.Sourcenext.SaveFile.FireMode.Manual
                Case Else : Return Nothing
            End Select
        End Get
    End Property

    ''' <summary>
    ''' Gets the mode the game's Auto/Manual button shows, read from the fourth byte (0x00 = Auto, 0x01 = Manual),
    ''' or Nothing when the item has no toggle (<see cref="CanSwitchFireMode"/> is False) or the byte is something else.
    ''' </summary>
    ''' <remarks>
    ''' <see cref="FireMode"/> (from the ID) says how the weapon fires; this says what the button shows and which mode
    ''' the next press moves away from. They agree on a save written by the game and can differ on a hand-edited one.
    ''' Use <see cref="WithFireMode"/> to change both together.
    ''' </remarks>
    <Description("Gets the mode the Auto/Manual button shows (fourth byte), or Nothing.")>
    Public ReadOnly Property ToggleMode As FireMode?
        Get
            If Not CanSwitchFireMode Then Return Nothing
            Select Case FourthByte
                Case &H0 : Return RE3.Sourcenext.SaveFile.FireMode.Auto
                Case &H1 : Return RE3.Sourcenext.SaveFile.FireMode.Manual
                Case Else : Return Nothing
            End Select
        End Get
    End Property

    ''' <summary>
    ''' Gets whether the game offers the Auto/Manual toggle for this item: its attribute must have the 0x10 flag.
    ''' This holds for any item, not only the M4A1; an M4A1 with attribute 0x00 to 0x0F shows no toggle.
    ''' </summary>
    <Description("Gets whether the game offers the Auto/Manual toggle for this item.")>
    Public ReadOnly Property CanSwitchFireMode As Boolean
        Get
            Return Attribute.HasFireModeSwitch()
        End Get
    End Property

    ''' <summary>
    ''' Returns a copy of this item switched to <paramref name="mode"/>, written the way the game writes it:
    ''' the item becomes an M4A1, whatever it was before.
    ''' This item is not changed.
    ''' </summary>
    ''' <exception cref="InvalidOperationException">Thrown when <see cref="CanSwitchFireMode"/> is False.</exception>
    ''' <remarks>
    ''' Sets the item ID (auto 0x0F / manual 0x0E), the fourth byte (auto 0x00 / manual 0x01, as the game
    ''' writes it when you press the toggle), turns on the Auto/Manual switch flag (0x10) and sets the
    ''' ammo display colour (auto = red, manual = green). Infinite ammo stays infinite; everything else (count,
    ''' percentage, and "no display" with the 0x10 flag) becomes a percentage, as observed in the game.
    ''' The ammo byte is kept. For example 0x17 (infinite, red, switch) becomes 0x13 for manual.
    ''' </remarks>
    <Description("Returns a copy of this M4A1 switched to the given fire mode.")>
    Public Function WithFireMode(mode As FireMode) As Item
        If Not CanSwitchFireMode Then
            Throw New InvalidOperationException($"This item has no Auto/Manual toggle (ID {ID}, attribute 0x{CByte(Attribute):X2}).")
        End If

        Dim displayMode = Attribute.GetDisplayMode()
        If displayMode <> AmmoDisplayMode.Infinite Then displayMode = AmmoDisplayMode.Percentage

        Dim copy = Me
        copy.ID = If(mode = RE3.Sourcenext.SaveFile.FireMode.Auto, ItemID.AssaultRifleAuto, ItemID.AssaultRifleManual)
        copy.FourthByte = If(mode = RE3.Sourcenext.SaveFile.FireMode.Auto, CByte(&H0), CByte(&H1))
        copy.Attribute = Compose(displayMode, If(mode = RE3.Sourcenext.SaveFile.FireMode.Auto, AmmoDisplayColor.Red, AmmoDisplayColor.Green), True)
        Return copy
    End Function

    ''' <summary>
    ''' Gets whether <see cref="ID"/> is an item ID known to the game (0x00 to 0x85).
    ''' </summary>
    ''' <remarks>
    ''' Per the save hacking guide, IDs 0x86 to 0xFF make the game crash when the inventory is accessed.
    ''' </remarks>
    <Description("Gets whether the item ID is known to the game.")>
    Public ReadOnly Property IsValid As Boolean
        Get
            Return [Enum].IsDefined(GetType(ItemID), ID)
        End Get
    End Property
End Structure
