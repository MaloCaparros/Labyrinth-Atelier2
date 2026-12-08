using Labyrinth.Items;

namespace LabyrinthTest.Items;

[TestFixture(Description = "Treasure unit test class")]
public class TreasureTest
{
    [Test]
    public void ConstructorInitializesProperties()
    {
        var test = new Treasure("Rubis", 250, TreasureRarity.Rare);

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.Name, Is.EqualTo("Rubis"));
        Assert.That(test.Value, Is.EqualTo(250));
        Assert.That(test.Rarity, Is.EqualTo(TreasureRarity.Rare));
        Assert.That(test, Is.InstanceOf<ICollectable>());
    }

    [Test]
    public void ConstructorAcceptsTheLowestValue() =>
        Assert.That(new Treasure("Pièce d'or", 1, TreasureRarity.Common).Value, Is.EqualTo(1));

    [TestCase(0)]
    [TestCase(-10)]
    public void ConstructorThrowsOnNegativeOrZeroValue(int value) =>
        Assert.That(() => new Treasure("Rubis", value, TreasureRarity.Rare), Throws.InstanceOf<ArgumentException>());

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void ConstructorThrowsOnEmptyName(string? name) =>
        Assert.That(() => new Treasure(name!, 250, TreasureRarity.Rare), Throws.InstanceOf<ArgumentException>());

    [Test]
    public void ToStringIsReadable() =>
        Assert.That(new Treasure("Rubis", 250, TreasureRarity.Rare).ToString(), Is.EqualTo("Treasure Rubis (Rare, 250 or)"));
}
