// Enums - string values matching C# API enum names
export const StatType = {
    Strength: 'Strength',
    Constitution: 'Constitution',
    Dexterity: 'Dexterity',
    Wisdom: 'Wisdom',
    Charisma: 'Charisma',
    Intelligence: 'Intelligence',
} as const;
export type StatType = (typeof StatType)[keyof typeof StatType];
