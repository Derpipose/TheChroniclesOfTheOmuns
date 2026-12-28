namespace ChroniclesTest;

using PlayerApp.Models;
using PlayerApp.Models.Enums;

public class ScifiSkillTests {

    private static ScifiCharacter CreateScifiCharacter(bool active = false, bool persisted = true, bool withCharacter = true) {
        var character = new Character(1, "TestCharacter");
        character.SimulatePersist(1);
        if (active) character.SetActive();
        var sc = new ScifiCharacter(character.Id);
        if (persisted) sc.SimulatePersist(1);
        if (withCharacter) sc.SimulateSetCharacter(character);
        return sc;
    }

    private static ScifiSkill CreateSkill(int id, SkillType type = SkillType.General, string? name = null) {
        var skill = new ScifiSkill(name ?? $"Skill{id}", StatType.Strength, type, SkillKind.Practical);
        skill.SimulatePersist(id);
        return skill;
    }

    private static List<ScifiSkillPick> Picks(SkillType type, int startId, params int[] amounts) =>
        amounts.Select((a, i) => new ScifiSkillPick(CreateSkill(startId + i, type), a)).ToList();

    // ScifiCharacterSkill

    [Fact]
    public void CharacterSkill_Constructor_SetsProperties() {
        var cs = new ScifiCharacterSkill(1, 2, 1, SkillSource.Creation);

        Assert.Equal(1, cs.ScifiCharacterId);
        Assert.Equal(2, cs.ScifiSkillId);
        Assert.Equal(1, cs.SkillAmount);
        Assert.Equal(SkillSource.Creation, cs.SourceType);
    }

    [Fact]
    public void CharacterSkill_Constructor_Throws_WhenAmountZero() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ScifiCharacterSkill(1, 1, 0, SkillSource.Creation));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CharacterSkill_Constructor_Throws_WhenCharacterIdNotPositive(int id) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ScifiCharacterSkill(id, 1, 1, SkillSource.Creation));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CharacterSkill_Constructor_Throws_WhenSkillIdNotPositive(int id) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ScifiCharacterSkill(1, id, 1, SkillSource.Creation));

    [Fact]
    public void CharacterSkill_UpdateSkillAmount_ChangesAmount() {
        var cs = new ScifiCharacterSkill(1, 1, 1, SkillSource.LevelUp);
        cs.UpdateSkillAmount(3);
        Assert.Equal(3, cs.SkillAmount);
    }

    [Fact]
    public void CharacterSkill_UpdateSkillAmount_Throws_WhenZero() {
        var cs = new ScifiCharacterSkill(1, 1, 1, SkillSource.LevelUp);
        Assert.Throws<ArgumentOutOfRangeException>(() => cs.UpdateSkillAmount(0));
        Assert.Equal(1, cs.SkillAmount);
    }

    // ScifiSkill

    [Fact]
    public void Skill_Update_ChangesAllFields() {
        var skill = CreateSkill(1);
        skill.Update("Hacking", StatType.Intelligence, SkillType.Specialization, SkillKind.Secondary);

        Assert.Equal("Hacking", skill.Name);
        Assert.Equal(StatType.Intelligence, skill.StatGovernor);
        Assert.Equal(SkillType.Specialization, skill.SkillType);
        Assert.Equal(SkillKind.Secondary, skill.SkillKind);
    }

    // AddSkill

    [Fact]
    public void AddSkill_AddsSkillWithAmountAndSource() {
        var sc = CreateScifiCharacter();

        sc.AddSkill(5, 1, SkillSource.Creation);

        var skill = Assert.Single(sc.Skills);
        Assert.Equal(5, skill.ScifiSkillId);
        Assert.Equal(1, skill.SkillAmount);
        Assert.Equal(SkillSource.Creation, skill.SourceType);
        Assert.Equal(sc.Id, skill.ScifiCharacterId);
    }

    [Fact]
    public void AddSkill_Throws_WhenCharacterNotLoaded() {
        var sc = CreateScifiCharacter(withCharacter: false);
        Assert.Throws<InvalidOperationException>(() => sc.AddSkill(1, 1, SkillSource.Creation));
    }

    [Fact]
    public void AddSkill_Throws_WhenSkillNotPersisted() {
        var sc = CreateScifiCharacter();
        Assert.Throws<InvalidOperationException>(() => sc.AddSkill(0, 1, SkillSource.Creation));
    }

    [Fact]
    public void AddSkill_Throws_WhenScifiCharacterNotPersisted() {
        var sc = CreateScifiCharacter(persisted: false);
        Assert.Throws<InvalidOperationException>(() => sc.AddSkill(1, 1, SkillSource.Creation));
    }

    [Theory]
    [InlineData(SkillSource.Creation)]
    [InlineData(SkillSource.Class)]
    [InlineData(SkillSource.Race)]
    [InlineData(SkillSource.Background)]
    [InlineData(SkillSource.None)]
    public void AddSkill_Throws_ForNonLevelUpSource_WhenCharacterActive(SkillSource source) {
        var sc = CreateScifiCharacter(active: true);
        Assert.Throws<InvalidOperationException>(() => sc.AddSkill(1, 1, source));
        Assert.Empty(sc.Skills);
    }

    [Fact]
    public void AddSkill_AllowsLevelUpSource_WhenCharacterActive() {
        var sc = CreateScifiCharacter(active: true);

        sc.AddSkill(1, 1, SkillSource.LevelUp);

        Assert.Single(sc.Skills);
    }

    // SetLevelOneSkills

    [Fact]
    public void SetLevelOneSkills_AddsAllPicksAsCreationSkills() {
        var sc = CreateScifiCharacter();
        var picks = new List<ScifiSkillPick> {
            new(CreateSkill(1, SkillType.General), 1),
            new(CreateSkill(2, SkillType.Specialization), 1),
        };

        sc.SetLevelOneSkills(picks);

        Assert.Equal(2, sc.Skills.Count);
        Assert.All(sc.Skills, s => Assert.Equal(SkillSource.Creation, s.SourceType));
        Assert.Contains(sc.Skills, s => s.ScifiSkillId == 1 && s.SkillAmount == 1);
        Assert.Contains(sc.Skills, s => s.ScifiSkillId == 2 && s.SkillAmount == 1);
    }

    [Fact]
    public void SetLevelOneSkills_EmptyList_Succeeds() {
        var sc = CreateScifiCharacter();
        sc.SetLevelOneSkills([]);
        Assert.Empty(sc.Skills);
    }

    [Fact]
    public void SetLevelOneSkills_Throws_WhenCharacterNotLoaded() {
        var sc = CreateScifiCharacter(withCharacter: false);
        Assert.Throws<InvalidOperationException>(() => sc.SetLevelOneSkills([]));
    }

    [Fact]
    public void SetLevelOneSkills_Throws_WhenCharacterActive() {
        var sc = CreateScifiCharacter(active: true);
        Assert.Throws<InvalidOperationException>(() => sc.SetLevelOneSkills(Picks(SkillType.General, 1, 1)));
    }

    [Fact]
    public void SetLevelOneSkills_Throws_WhenDuplicateSkill() {
        var sc = CreateScifiCharacter();
        var skill = CreateSkill(1);
        var picks = new List<ScifiSkillPick> { new(skill, 1), new(skill, -2) };

        Assert.Throws<InvalidOperationException>(() => sc.SetLevelOneSkills(picks));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(-1)]
    [InlineData(-3)]
    [InlineData(-5)]
    public void SetLevelOneSkills_Throws_WhenAmountInvalid(int amount) {
        var sc = CreateScifiCharacter();
        Assert.Throws<InvalidOperationException>(() => sc.SetLevelOneSkills(Picks(SkillType.General, 1, amount)));
    }

    [Fact]
    public void SetLevelOneSkills_Throws_WhenSkillNotPersisted() {
        var sc = CreateScifiCharacter();
        var picks = new List<ScifiSkillPick> {
            new(new ScifiSkill("Unsaved", StatType.Strength, SkillType.General, SkillKind.Practical), 1)
        };

        Assert.Throws<InvalidOperationException>(() => sc.SetLevelOneSkills(picks));
    }

    [Fact]
    public void SetLevelOneSkills_AllowsExactlyThreeGeneralPoints() {
        var sc = CreateScifiCharacter();
        sc.SetLevelOneSkills(Picks(SkillType.General, 1, 1, 1, 1));
        Assert.Equal(3, sc.Skills.Count);
    }

    [Fact]
    public void SetLevelOneSkills_Throws_WhenTooManyGeneralPoints() {
        var sc = CreateScifiCharacter();
        Assert.Throws<InvalidOperationException>(() =>
            sc.SetLevelOneSkills(Picks(SkillType.General, 1, 1, 1, 1, 1)));
    }

    [Fact]
    public void SetLevelOneSkills_AllowsExactlyFourSpecializationPoints() {
        var sc = CreateScifiCharacter();
        sc.SetLevelOneSkills(Picks(SkillType.Specialization, 1, 1, 1, 1, 1));
        Assert.Equal(4, sc.Skills.Count);
    }

    [Fact]
    public void SetLevelOneSkills_Throws_WhenTooManySpecializationPoints() {
        var sc = CreateScifiCharacter();
        Assert.Throws<InvalidOperationException>(() =>
            sc.SetLevelOneSkills(Picks(SkillType.Specialization, 1, 1, 1, 1, 1, 1)));
    }

    [Fact]
    public void SetLevelOneSkills_NegativeTwoGeneral_GrantsOneExtraGeneralPoint() {
        var sc = CreateScifiCharacter();
        var picks = Picks(SkillType.General, 1, -2, 1, 1, 1, 1);

        sc.SetLevelOneSkills(picks);

        Assert.Equal(5, sc.Skills.Count);
    }

    [Fact]
    public void SetLevelOneSkills_NegativeFourGeneral_GrantsTwoExtraGeneralPoints() {
        var sc = CreateScifiCharacter();
        var picks = Picks(SkillType.General, 1, -4, 1, 1, 1, 1, 1);

        sc.SetLevelOneSkills(picks);

        Assert.Equal(6, sc.Skills.Count);
    }

    [Fact]
    public void SetLevelOneSkills_Throws_WhenGeneralExceedsEvenWithPenalty() {
        var sc = CreateScifiCharacter();
        var picks = Picks(SkillType.General, 1, -2, 1, 1, 1, 1, 1);

        Assert.Throws<InvalidOperationException>(() => sc.SetLevelOneSkills(picks));
    }

    [Fact]
    public void SetLevelOneSkills_NegativeTwoSpecialization_GrantsOneExtraSpecializationPoint() {
        var sc = CreateScifiCharacter();
        var picks = Picks(SkillType.Specialization, 1, -2, 1, 1, 1, 1, 1);

        sc.SetLevelOneSkills(picks);

        Assert.Equal(6, sc.Skills.Count);
    }

    [Fact]
    public void SetLevelOneSkills_NegativeFourSpecialization_GrantsTwoExtraSpecializationPoints() {
        var sc = CreateScifiCharacter();
        var picks = Picks(SkillType.Specialization, 1, -4, 1, 1, 1, 1, 1, 1);

        sc.SetLevelOneSkills(picks);

        Assert.Equal(7, sc.Skills.Count);
    }

    [Fact]
    public void SetLevelOneSkills_GeneralPenaltyDoesNotGrantSpecializationPoints() {
        var sc = CreateScifiCharacter();
        var picks = Picks(SkillType.General, 1, -4)
            .Concat(Picks(SkillType.Specialization, 10, 1, 1, 1, 1, 1)).ToList();

        Assert.Throws<InvalidOperationException>(() => sc.SetLevelOneSkills(picks));
    }

    [Fact]
    public void SetLevelOneSkills_SpecializationPenaltyDoesNotGrantGeneralPoints() {
        var sc = CreateScifiCharacter();
        var picks = Picks(SkillType.Specialization, 1, -4)
            .Concat(Picks(SkillType.General, 10, 1, 1, 1, 1)).ToList();

        Assert.Throws<InvalidOperationException>(() => sc.SetLevelOneSkills(picks));
    }

    [Fact]
    public void SetLevelOneSkills_StoresNegativeAmounts() {
        var sc = CreateScifiCharacter();
        sc.SetLevelOneSkills(Picks(SkillType.General, 1, -2, -4));

        Assert.Contains(sc.Skills, s => s.ScifiSkillId == 1 && s.SkillAmount == -2);
        Assert.Contains(sc.Skills, s => s.ScifiSkillId == 2 && s.SkillAmount == -4);
    }

    [Fact]
    public void SetLevelOneSkills_ReplacesPreviousCreationSkills() {
        var sc = CreateScifiCharacter();
        sc.SetLevelOneSkills(Picks(SkillType.General, 1, 1, 1));

        sc.SetLevelOneSkills(Picks(SkillType.General, 10, 1));

        var skill = Assert.Single(sc.Skills);
        Assert.Equal(10, skill.ScifiSkillId);
    }

    [Fact]
    public void SetLevelOneSkills_KeepsNonCreationSkills() {
        var sc = CreateScifiCharacter();
        sc.AddSkill(99, 1, SkillSource.Class);

        sc.SetLevelOneSkills(Picks(SkillType.General, 1, 1));

        Assert.Equal(2, sc.Skills.Count);
        Assert.Contains(sc.Skills, s => s.ScifiSkillId == 99 && s.SourceType == SkillSource.Class);
        Assert.Contains(sc.Skills, s => s.ScifiSkillId == 1 && s.SourceType == SkillSource.Creation);
    }

    [Fact]
    public void SetLevelOneSkills_InvalidPicks_LeaveExistingSkillsUntouched() {
        var sc = CreateScifiCharacter();
        sc.SetLevelOneSkills(Picks(SkillType.General, 1, 1));

        Assert.Throws<InvalidOperationException>(() =>
            sc.SetLevelOneSkills(Picks(SkillType.General, 10, 1, 1, 1, 1)));

        var skill = Assert.Single(sc.Skills);
        Assert.Equal(1, skill.ScifiSkillId);
    }
}
