Imports System.ComponentModel

''' <summary>
''' Defines the attribute of an item, specifically how its ammo is displayed.
''' </summary>
''' <remarks>
''' The attribute byte is made of three parts, which <see cref="ItemAttributeInfo"/> reads and composes:
''' <list type="bullet">
''' <item>bits 0-1: display mode (<see cref="AmmoDisplayMode"/>): 0 none, 1 count, 2 percentage, 3 infinite;</item>
''' <item>bits 2-3: colour (<see cref="AmmoDisplayColor"/>): 0 green, 1 red, 2 yellow, 3 blue;</item>
''' <item>bit 4 (0x10): the weapon has an Auto/Manual switch (the M4A1). Switching in the game also changes the
''' item ID and rewrites the colour (red = auto, green = manual).</item>
''' </list>
''' Values were found by experiment in the game; the PC guide does not list yellow or the 0x10 flag.
''' Any byte value can still be stored in an <see cref="ItemAttribute"/>, whether or not it has a name here.
''' </remarks>
Public Enum ItemAttribute As Byte
    ''' <summary>
    ''' Use this for (puzzle) items that don't have the ammo display.
    ''' </summary>
    <Description("No Ammo Display")>
    NoAmmoDisplay = &H0

    ''' <summary>
    ''' Ammo remaining display (Green)
    ''' </summary>
    <Description("Ammo remaining display (Green)")>
    AmmoDisplayGreen = &H1

    ''' <summary>
    ''' % (percentage) of ammo remaining display (Green)
    ''' </summary>
    <Description("% (percentage) of ammo remaining display (Green)")>
    AmmoDisplayPercentageGreen = &H2

    ''' <summary>
    ''' Infinite ammo (Green)
    ''' </summary>
    <Description("Infinite ammo (Green)")>
    AmmoDisplayInfiniteGreen = &H3

    ''' <summary>
    ''' Ammo remaining display (Red)
    ''' </summary>
    <Description("Ammo remaining display (Red)")>
    AmmoDisplayRed = &H5

    ''' <summary>
    ''' % (percentage) of ammo remaining display (Red)
    ''' </summary>
    <Description("% (percentage) of ammo remaining display (Red)")>
    AmmoDisplayPercentageRed = &H6

    ''' <summary>
    ''' Infinite ammo (Red)
    ''' </summary>
    <Description("Infinite ammo (Red)")>
    AmmoDisplayInfiniteRed = &H7

    ''' <summary>
    ''' Ammo remaining display (Yellow)
    ''' </summary>
    <Description("Ammo remaining display (Yellow)")>
    AmmoDisplayYellow = &H9

    ''' <summary>
    ''' % (percentage) of ammo remaining display (Yellow)
    ''' </summary>
    <Description("% (percentage) of ammo remaining display (Yellow)")>
    AmmoDisplayPercentageYellow = &HA

    ''' <summary>
    ''' Infinite ammo (Yellow)
    ''' </summary>
    <Description("Infinite ammo (Yellow)")>
    AmmoDisplayInfiniteYellow = &HB

    ''' <summary>
    ''' Ammo remaining display (Blue)
    ''' </summary>
    <Description("Ammo remaining display (Blue)")>
    AmmoDisplayBlue = &HD

    ''' <summary>
    ''' % (percentage) of ammo remaining display (Blue)
    ''' </summary>
    <Description("% (percentage) of ammo remaining display (Blue)")>
    AmmoDisplayPercentageBlue = &HE

    ''' <summary>
    ''' Infinite ammo (Blue)
    ''' </summary>
    <Description("Infinite ammo (Blue)")>
    AmmoDisplayInfiniteBlue = &HF

    ''' <summary>
    ''' Ammo remaining display (Green) + Auto/Manual switch
    ''' </summary>
    <Description("Ammo remaining display (Green) + Auto/Manual switch")>
    AmmoDisplayGreen_FireModeSwitch = &H11

    ''' <summary>
    ''' % (percentage) of ammo remaining display (Green) + Auto/Manual switch
    ''' </summary>
    <Description("% (percentage) of ammo remaining display (Green) + Auto/Manual switch")>
    AmmoDisplayPercentageGreen_FireModeSwitch = &H12

    ''' <summary>
    ''' Infinite ammo (Green) + Auto/Manual switch
    ''' </summary>
    <Description("Infinite ammo (Green) + Auto/Manual switch")>
    AmmoDisplayInfiniteGreen_FireModeSwitch = &H13

    ''' <summary>
    ''' Ammo remaining display (Red) + Auto/Manual switch
    ''' </summary>
    <Description("Ammo remaining display (Red) + Auto/Manual switch")>
    AmmoDisplayRed_FireModeSwitch = &H15

    ''' <summary>
    ''' % (percentage) of ammo remaining display (Red) + Auto/Manual switch
    ''' </summary>
    <Description("% (percentage) of ammo remaining display (Red) + Auto/Manual switch")>
    AmmoDisplayPercentageRed_FireModeSwitch = &H16

    ''' <summary>
    ''' Infinite ammo (Red) + Auto/Manual switch
    ''' </summary>
    <Description("Infinite ammo (Red) + Auto/Manual switch")>
    AmmoDisplayInfiniteRed_FireModeSwitch = &H17

    ''' <summary>
    ''' Ammo remaining display (Yellow) + Auto/Manual switch
    ''' </summary>
    <Description("Ammo remaining display (Yellow) + Auto/Manual switch")>
    AmmoDisplayYellow_FireModeSwitch = &H19

    ''' <summary>
    ''' % (percentage) of ammo remaining display (Yellow) + Auto/Manual switch
    ''' </summary>
    <Description("% (percentage) of ammo remaining display (Yellow) + Auto/Manual switch")>
    AmmoDisplayPercentageYellow_FireModeSwitch = &H1A

    ''' <summary>
    ''' Infinite ammo (Yellow) + Auto/Manual switch
    ''' </summary>
    <Description("Infinite ammo (Yellow) + Auto/Manual switch")>
    AmmoDisplayInfiniteYellow_FireModeSwitch = &H1B

    ''' <summary>
    ''' Ammo remaining display (Blue) + Auto/Manual switch
    ''' </summary>
    <Description("Ammo remaining display (Blue) + Auto/Manual switch")>
    AmmoDisplayBlue_FireModeSwitch = &H1D

    ''' <summary>
    ''' % (percentage) of ammo remaining display (Blue) + Auto/Manual switch
    ''' </summary>
    <Description("% (percentage) of ammo remaining display (Blue) + Auto/Manual switch")>
    AmmoDisplayPercentageBlue_FireModeSwitch = &H1E

    ''' <summary>
    ''' Infinite ammo (Blue) + Auto/Manual switch
    ''' </summary>
    <Description("Infinite ammo (Blue) + Auto/Manual switch")>
    AmmoDisplayInfiniteBlue_FireModeSwitch = &H1F
End Enum
