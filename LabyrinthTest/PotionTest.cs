using Labyrinth.Items;

namespace LabyrinthTest.Items;

[TestFixture(Description = "Potion unit test class")]
public class PotionTest
{
    #region Constructor
    [Test]
    public void ConstructorInitializesProperties()
    {
        var test = new Potion(PotionKind.Healing, 5, 3);

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.Kind, Is.EqualTo(PotionKind.Healing));
        Assert.That(test.Power, Is.EqualTo(5));
        Assert.That(test.Doses, Is.EqualTo(3));
        Assert.That(test, Is.InstanceOf<ICollectable>());
    }

    [Test]
    public void ConstructorHasOneDoseByDefault() =>
        Assert.That(new Potion(PotionKind.Speed, 2).Doses, Is.EqualTo(1));

    [TestCase(1)]
    [TestCase(10)]
    public void ConstructorAcceptsPowerBounds(int power) =>
        Assert.That(new Potion(PotionKind.Strength, power).Power, Is.EqualTo(power));

    [TestCase(0)]
    [TestCase(11)]
    [TestCase(-1)]
    public void ConstructorThrowsOnPowerOutOfRange(int power) =>
        Assert.That(() => new Potion(PotionKind.Strength, power), Throws.InstanceOf<ArgumentException>());

    [TestCase(0)]
    [TestCase(-2)]
    public void ConstructorThrowsWithoutDose(int doses) =>
        Assert.That(() => new Potion(PotionKind.Healing, 5, doses), Throws.InstanceOf<ArgumentException>());
    #endregion

    #region IsHarmful
    [TestCase(PotionKind.Healing, false)]
    [TestCase(PotionKind.Strength, false)]
    [TestCase(PotionKind.Speed, false)]
    [TestCase(PotionKind.Poison, true)]
    public void IsHarmfulOnlyForPoison(PotionKind kind, bool expected) =>
        Assert.That(new Potion(kind, 5).IsHarmful, Is.EqualTo(expected));
    #endregion

    #region Drink
    [Test]
    public void DrinkConsumesOneDose()
    {
        var test = new Potion(PotionKind.Healing, 5, 2);

        test.Drink();

        Assert.That(test.Doses, Is.EqualTo(1));
    }

    [Test]
    public void DrinkTheLastDoseEmptiesThePotion()
    {
        var test = new Potion(PotionKind.Healing, 5);

        test.Drink();

        Assert.That(test.Doses, Is.Zero);
    }

    [Test]
    public void DrinkThrowsWhenNoDoseLeft()
    {
        var test = new Potion(PotionKind.Healing, 5);

        test.Drink();

        using var all = Assert.EnterMultipleScope();

        Assert.Throws<InvalidOperationException>(test.Drink);
        Assert.That(test.Doses, Is.Zero);
    }

    [Test]
    public void DosesCannotBeSetNegative() =>
        Assert.That(() => new Potion(PotionKind.Healing, 5).Doses = -1, Throws.InstanceOf<ArgumentException>());
    #endregion

    [Test]
    public void ToStringIsReadable() =>
        Assert.That(new Potion(PotionKind.Poison, 7, 2).ToString(), Is.EqualTo("Potion Poison (puissance 7, 2 doses)"));
}
