Imports System.Runtime.CompilerServices

''' <summary>
''' How an item's ammo or uses are shown (bits 0-1 of <see cref="ItemAttribute"/>).
''' </summary>
Public Enum AmmoDisplayMode As Byte
    ''' <summary>No ammo display (puzzle items).</summary>
    None = 0
    ''' <summary>Remaining ammo as a number.</summary>
    Count = 1
    ''' <summary>Remaining ammo as a percentage.</summary>
    Percentage = 2
    ''' <summary>Infinite ammo.</summary>
    Infinite = 3
End Enum

''' <summary>
''' Colour of the ammo display (bits 2-3 of <see cref="ItemAttribute"/>).
''' </summary>
Public Enum AmmoDisplayColor As Byte
    Green = 0
    Red = 1
    Yellow = 2
    Blue = 3
End Enum

''' <summary>
''' Reads and builds the parts of an <see cref="ItemAttribute"/>: display mode, colour, and the
''' Auto/Manual switch flag.
''' </summary>
''' <remarks>
''' <code>
''' 0x17 = 0001 0111
'''        |||| ||++- display mode: 00 none, 01 count, 10 percentage, 11 infinite
'''        |||| ++--- colour:       00 green, 01 red, 10 yellow, 11 blue
'''        |||+------ 0x10: the weapon has an Auto/Manual switch
''' </code>
''' Found by experiment in the game. Combinations that were never tried (for example a colour with display mode
''' <see cref="AmmoDisplayMode.None"/>, or the higher bits 0x20-0x80) are still unverified.
''' </remarks>
Public Module ItemAttributeInfo
    Private Const ModeMask As Byte = &H3
    Private Const ColorMask As Byte = &HC
    Private Const FireModeSwitchBit As Byte = &H10

    ''' <summary>Gets how the ammo is displayed.</summary>
    <Extension>
    Public Function GetDisplayMode(attribute As ItemAttribute) As AmmoDisplayMode
        Return CType(CByte(attribute) And ModeMask, AmmoDisplayMode)
    End Function

    ''' <summary>Gets the colour of the ammo display.</summary>
    <Extension>
    Public Function GetColor(attribute As ItemAttribute) As AmmoDisplayColor
        Return CType((CByte(attribute) And ColorMask) >> 2, AmmoDisplayColor)
    End Function

    ''' <summary>Gets whether the weapon has an Auto/Manual switch (bit 0x10).</summary>
    <Extension>
    Public Function HasFireModeSwitch(attribute As ItemAttribute) As Boolean
        Return (CByte(attribute) And FireModeSwitchBit) <> 0
    End Function

    ''' <summary>Returns a copy of the attribute with a different display mode. Other bits are kept.</summary>
    <Extension>
    Public Function WithDisplayMode(attribute As ItemAttribute, mode As AmmoDisplayMode) As ItemAttribute
        Return CType((CByte(attribute) And Not ModeMask) Or (CByte(mode) And ModeMask), ItemAttribute)
    End Function

    ''' <summary>Returns a copy of the attribute with a different colour. Other bits are kept.</summary>
    <Extension>
    Public Function WithColor(attribute As ItemAttribute, color As AmmoDisplayColor) As ItemAttribute
        Return CType((CByte(attribute) And Not ColorMask) Or ((CByte(color) << 2) And ColorMask), ItemAttribute)
    End Function

    ''' <summary>Returns a copy of the attribute with the Auto/Manual switch flag set or cleared. Other bits are kept.</summary>
    <Extension>
    Public Function WithFireModeSwitch(attribute As ItemAttribute, enabled As Boolean) As ItemAttribute
        Dim b = CByte(attribute)
        Return CType(If(enabled, b Or FireModeSwitchBit, b And Not FireModeSwitchBit), ItemAttribute)
    End Function

    ''' <summary>Builds an attribute from its parts.</summary>
    Public Function Compose(mode As AmmoDisplayMode, color As AmmoDisplayColor, Optional fireModeSwitch As Boolean = False) As ItemAttribute
        Return ItemAttribute.NoAmmoDisplay.WithDisplayMode(mode).WithColor(color).WithFireModeSwitch(fireModeSwitch)
    End Function
End Module
