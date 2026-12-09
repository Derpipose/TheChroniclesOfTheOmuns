namespace PlayerApp.Models.Enums;

public enum ModifierType {
    Strength = 0,
    Dexterity = 1,
    Constitution = 2,
    Intelligence = 3,
    Wisdom = 4,
    Charisma = 5,
    ArmorClass = 6,
    Health = 7,
    Unassigned = 8,
    DamageResist = 9,
    MaxHealth = 10,
}

public enum ModifierSource {
    Race = 0,
    Subrace = 1,
    RacePick = 2,
    SubracePick = 3,
    Class = 4,
    Background = 5,
    Talent = 6
}
