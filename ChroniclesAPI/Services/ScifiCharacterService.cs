using ChroniclesAPI.Exceptions;
using Microsoft.EntityFrameworkCore;
using PlayerApp.Models.Database;
using PlayerApp.Models.Enums;

namespace ChroniclesAPI.Services;

public class ScifiCharacterService(AppDbContext db)
{

    public async Task<List<ScifiPlayableSkill>> GetAllScifiSkillsForCharacterAsync(int characterId)
    {

        if (characterId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(characterId), "Character ID must be positive.");
        }

        var scifiCharacter = await db.ScifiCharacters
            .Include(sc => sc.Skills)
            .Include(sc => sc.Modifiers)
            .FirstOrDefaultAsync(sc => sc.CharacterId == characterId);

        if (scifiCharacter == null)
        {
            throw new NotFoundException($"Scifi character with ID {characterId} not found.");
        }

        var skills = await db.ScifiSkills
                            .OrderBy(s => s.SkillKind)
                            .ThenBy(s => s.Name)
                            .ToListAsync();

        if (skills.Count == 0)
        {
            throw new InvalidOperationException("No scifi skills found in the database.");
        }

        var stats = await db.CharacterStats
            .FirstOrDefaultAsync(cs => cs.CharacterId == characterId);
        if (stats == null)
        {
            throw new NotFoundException("Character stats not found.");
        }

        return skills.Select(skill => new ScifiPlayableSkill(
            skill.Id,
            skill.Name,
            scifiCharacter.GetSkillTotal(skill, stats),
            scifiCharacter.GetSkillPoints(skill.Id),
            skill.StatGovernor,
            skill.SkillType,
            skill.SkillKind
        )).ToList();
    }

    public async Task PickScifiSkillsAsync(List<ScifSkillPick> skillPicks, int characterId)
    {
        if (skillPicks == null || skillPicks.Count == 0)
        {
            throw new ArgumentException("Skill picks cannot be null or empty.", nameof(skillPicks));
        }

        var scifiCharacter = await db.ScifiCharacters
            .Include(sc => sc.Skills)
            .FirstOrDefaultAsync(sc => sc.CharacterId == characterId);

        if (scifiCharacter == null)
        {
            throw new NotFoundException($"Scifi character with ID {characterId} not found.");
        }

        foreach (var pick in skillPicks)
        {
            var skill = await db.ScifiSkills.FindAsync(pick.Skill.Id);
            if (skill == null)
            {
                throw new NotFoundException($"Scifi skill with ID {pick.Skill.Id} not found.");
            }

        }

        await db.SaveChangesAsync();
    }

    public record ScifSkillPick(ScifiSkill Skill, int Points);

    public record ScifiPlayableSkill(int Id, string Name, int SkillTotal, int SkillPoints, StatType StatGovernor, SkillType SkillType, SkillKind SkillKind);
}