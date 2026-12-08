using Labyrinth.Items;

namespace LabyrinthTest.Items;

[TestFixture(Description = "Weapon unit test class")]
public class WeaponTest
{
    #region Constructor
    [Test]
    public void ConstructorInitializesProperties()
    {
        var test = new Weapon("Épée", 12, 3, 2.5);

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.Name, Is.EqualTo("Épée"));
        Assert.That(test.Damage, Is.EqualTo(12));
        Assert.That(test.Durability, Is.EqualTo(3));
        Assert.That(test.Weight, Is.EqualTo(2.5));
        Assert.That(test.IsBroken, Is.False);
        Assert.That(test, Is.InstanceOf<ICollectable>());
    }

    [Test]
    public void ConstructorAcceptsABrokenWeapon() =>
        Assert.That(new Weapon("Hache", 8, 0, 4).IsBroken, Is.True);

    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void ConstructorThrowsOnEmptyName(string? name) =>
        Assert.That(() => new Weapon(name!, 12, 3, 2.5), Throws.InstanceOf<ArgumentException>());

    [TestCase(0)]
    [TestCase(-5)]
    public void ConstructorThrowsOnNegativeOrZeroDamage(int damage) =>
        Assert.That(() => new Weapon("Épée", damage, 3, 2.5), Throws.InstanceOf<ArgumentException>());

    [Test]
    public void ConstructorThrowsOnNegativeDurability() =>
        Assert.That(() => new Weapon("Épée", 12, -1, 2.5), Throws.InstanceOf<ArgumentException>());

    [TestCase(0)]
    [TestCase(-1.5)]
    public void ConstructorThrowsOnNegativeOrZeroWeight(double weight) =>
        Assert.That(() => new Weapon("Épée", 12, 3, weight), Throws.InstanceOf<ArgumentException>());
    #endregion

    #region Use
    [Test]
    public void UseReducesDurabilityByOne()
    {
        var test = new Weapon("Épée", 12, 3, 2.5);

        test.Use();

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.Durability, Is.EqualTo(2));
        Assert.That(test.IsBroken, Is.False);
    }

    [Test]
    public void UseTheLastDurabilityBreaksTheWeapon()
    {
        var test = new Weapon("Épée", 12, 1, 2.5);

        test.Use();

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.Durability, Is.Zero);
        Assert.That(test.IsBroken, Is.True);
    }

    [Test]
    public void UseThrowsWhenBroken()
    {
        var test = new Weapon("Hache", 8, 0, 4);

        using var all = Assert.EnterMultipleScope();

        Assert.Throws<InvalidOperationException>(test.Use);
        Assert.That(test.Durability, Is.Zero);
    }
    #endregion

    [Test]
    public void ToStringIsReadable()
    {
        using var all = Assert.EnterMultipleScope();

        Assert.That(new Weapon("Épée", 12, 3, 2.5).ToString(), Is.EqualTo("Weapon Épée (12 dégâts, durabilité 3, 2.5 kg)"));
        Assert.That(new Weapon("Hache", 8, 0, 4).ToString(), Is.EqualTo("Weapon Hache (8 dégâts, durabilité 0, 4 kg, cassée)"));
    }
}
