import type { StatType } from "../globalTypes";

export interface ScifiCharacterSkill {
    id: number;
    name: string;
    skillTotal: number;
    skillPoints: number;
    statGovernor: StatType;
    skillType: ScifiSkillType;
    skillKind: ScifiSkillKind;
}

export interface ScifiSkillUpdate {
    skillId: number;
    amount: 1 | -2 | -4;
}


// public enum SkillType {
//     General, 
//     Specialization
// }

// public enum SkillKind {
//     Specialization,
//     Practical,
//     Secondary
// }
export const ScifiSkillType = {
    General: 'General',
    Specialization: 'Specialization',
} as const;

export type ScifiSkillType = (typeof ScifiSkillType)[keyof typeof ScifiSkillType];


export const ScifiSkillKind = {
    Specialization: 'Specialization',
    Practical: 'Practical',
    Secondary: 'Secondary',
} as const;

export type ScifiSkillKind = (typeof ScifiSkillKind)[keyof typeof ScifiSkillKind]; 
