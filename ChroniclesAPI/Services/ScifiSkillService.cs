using PlayerApp.Models.Database;
using PlayerApp.Models;
using PlayerApp.Models.Enums;
using Microsoft.EntityFrameworkCore;
using ChroniclesAPI.Exceptions;

namespace ChroniclesAPI.Services;


public class ScifiSkillService(AppDbContext db) {

    // Not currently used, but will be possibly used in the future for additional skills. 
    public async Task CreateScifiSkillAsync(ScifiSkillDto skillDto) {

        var exists = await db.ScifiSkills.AnyAsync(s =>
            s.Name == skillDto.Name && s.SkillKind == skillDto.SkillKind);

        if (exists) {
            throw new ConflictException($"Skill '{skillDto.Name}' ({skillDto.SkillKind}) already exists.");
        }
        var skill = new ScifiSkill (
            name: skillDto.Name,
            Governor: skillDto.StatGovernor,
            skillType: skillDto.SkillType,
            skillKind: skillDto.SkillKind
        );

        db.ScifiSkills.Add(skill);
        await db.SaveChangesAsync();
    }

    public async Task<bool> UpsertScifiSkillAsync(ScifiSkillDto skillDto) {
        var skill = await db.ScifiSkills.FirstOrDefaultAsync(s => s.Name == skillDto.Name && s.SkillKind == skillDto.SkillKind);
        bool returnValue = false;

        if (skill == null) {
            skill = new ScifiSkill(
                name: skillDto.Name,
                Governor: skillDto.StatGovernor,
                skillType: skillDto.SkillType,
                skillKind: skillDto.SkillKind
            );
            db.ScifiSkills.Add(skill);
            returnValue = true;
        } else {
            skill.Update(
                name: skillDto.Name,
                Governor: skillDto.StatGovernor,
                skillType: skillDto.SkillType,
                skillKind: skillDto.SkillKind
            );
        }

        await db.SaveChangesAsync();
        return returnValue;
    }
}



public record ScifiSkillDto(string Name, SkillType SkillType, SkillKind SkillKind, StatType StatGovernor);