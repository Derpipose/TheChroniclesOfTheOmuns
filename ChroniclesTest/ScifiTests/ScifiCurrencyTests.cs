namespace ChroniclesTest;

using PlayerApp.Models;
using PlayerApp.Models.Enums;
using PlayerApp.Models.Dice;
public class ScifiCurrencyTests {
    [Fact]
    public void UpdateRalliIncreaseWorks() {
        Character character = new(1, "TestCharacter");
        character.SimulatePersist(1);

        ScifiCharacter scifiCharacter = new(character.Id);
        scifiCharacter.SimulateSetCharacter(character);
        scifiCharacter.SimulatePersist(1);

        Assert.Equal(0, scifiCharacter.Ralli);
        scifiCharacter.UpdateRalli(50);
        Assert.Equal(50, scifiCharacter.Ralli);
    }

    [Fact]
    public void UpdateRalliNegativeWorks() {
        Character character = new(1, "TestCharacter");
        character.SimulatePersist(1);

        ScifiCharacter scifiCharacter = new(character.Id);
        scifiCharacter.SimulateSetCharacter(character);
        scifiCharacter.UpdateRalli(50);
        scifiCharacter.SimulatePersist(1);

        scifiCharacter.UpdateRalli(-20);
        Assert.Equal(30, scifiCharacter.Ralli);
    }

    [Fact]
    public void UpdateRalliToZeroWorks() {
        Character character = new(1, "TestCharacter");
        character.SimulatePersist(1);

        ScifiCharacter scifiCharacter = new(character.Id);
        scifiCharacter.SimulateSetCharacter(character);
        scifiCharacter.UpdateRalli(30);
        scifiCharacter.SimulatePersist(1);

        scifiCharacter.UpdateRalli(-30);
        Assert.Equal(0, scifiCharacter.Ralli);
    }

    [Fact]
    public void UpdateRalliBelowZeroThrows() {
        Character character = new(1, "TestCharacter");
        character.SimulatePersist(1);

        ScifiCharacter scifiCharacter = new(character.Id);
        scifiCharacter.SimulateSetCharacter(character);
        scifiCharacter.UpdateRalli(30);
        Assert.Throws<InvalidOperationException>(() => scifiCharacter.UpdateRalli(-40));
        Assert.Equal(30, scifiCharacter.Ralli);
    }

    [Fact]
    public void UpdateRalliByZeroWorks() {
        Character character = new(1, "TestCharacter");
        character.SimulatePersist(1);

        ScifiCharacter scifiCharacter = new(character.Id);
        scifiCharacter.SimulateSetCharacter(character);
        scifiCharacter.UpdateRalli(50);

        Assert.Equal(50, scifiCharacter.Ralli);
        scifiCharacter.UpdateRalli(0);
        Assert.Equal(50, scifiCharacter.Ralli);
    }

    [Fact]
    public void SetRalliWorks() {
        Character character = new(1, "TestCharacter");
        character.SimulatePersist(1);

        ScifiCharacter scifiCharacter = new(character.Id);
        scifiCharacter.SimulateSetCharacter(character);
        scifiCharacter.SetRalli(100);
        Assert.Equal(100, scifiCharacter.Ralli);
    }

    [Fact]
    public void SetRalliToNegativeThrows() {
        Character character = new(1, "TestCharacter");
        character.SimulatePersist(1);

        ScifiCharacter scifiCharacter = new(character.Id);
        scifiCharacter.SimulateSetCharacter(character);
        Assert.Throws<ArgumentOutOfRangeException>(() => scifiCharacter.SetRalli(-1));
        Assert.Equal(0, scifiCharacter.Ralli);
    }

    [Fact]
    public void UpdateRalliOnActiveCharacterWorks() {
        Character character = new(1, "TestCharacter");
        character.SetActive();
        character.SimulatePersist(1);


        ScifiCharacter scifiCharacter = new(character.Id);
        scifiCharacter.SimulateSetCharacter(character);
        scifiCharacter.UpdateRalli(10);
        Assert.Equal(10, scifiCharacter.Ralli);
    }
}
