''' <summary>
''' The fire mode of the M4A1 assault rifle, which can be switched in the game.
''' </summary>
Public Enum FireMode As Byte
    ''' <summary>Manual mode (<see cref="ItemID.AssaultRifleManual"/>); the ammo display is green.</summary>
    Manual = 0
    ''' <summary>Auto mode (<see cref="ItemID.AssaultRifleAuto"/>); the ammo display is red.</summary>
    Auto = 1
End Enum
