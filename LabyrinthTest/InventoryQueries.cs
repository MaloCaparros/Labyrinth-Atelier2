using Labyrinth.Items;

namespace LabyrinthTest.Items;

[TestFixture(Description = "Linq queries on an inventory of treasures, potions, weapons and keys")]
public class InventoryQueries
{
    private MyInventory _inventory = new();

    private IEnumerable<ICollectable> Items => _inventory.Items;

    private IEnumerable<Treasure> Treasures => Items.OfType<Treasure>();

    private IEnumerable<Potion> Potions => Items.OfType<Potion>();

    private IEnumerable<Weapon> Weapons => Items.OfType<Weapon>();
    
    private static MyInventory NewInventory(params ICollectable[] items)
    {
        var inventory = new MyInventory();

        foreach (var item in items)
        {
            inventory.MoveItemFrom(new MyInventory(item));
        }
        return inventory;
    }

    [SetUp]
    public void CreateInventory() => _inventory = NewInventory(
        new Treasure("Rubis", 250, TreasureRarity.Rare),
        new Treasure("Couronne", 1200, TreasureRarity.Legendary),
        new Treasure("Pièce d'or", 10, TreasureRarity.Common),
        new Treasure("Pièce d'or", 15, TreasureRarity.Common),
        new Treasure("Saphir", 80, TreasureRarity.Common),
        new Treasure("Sceptre", 900, TreasureRarity.Legendary),
        new Potion(PotionKind.Healing, 5, 3),
        new Potion(PotionKind.Strength, 7, 1),
        new Potion(PotionKind.Speed, 4, 2),
        new Potion(PotionKind.Poison, 9, 2),
        new Weapon("Épée", 12, 20, 3.5),
        new Weapon("Hache", 12, 0, 6.0),
        new Weapon("Dague", 6, 35, 0.8),
        new Key(),
        new Key()
    );

    #region Filtering
    [Test]
    public void AllTreasures() =>
        Assert.That(Items.OfType<Treasure>().Count(), Is.EqualTo(6));

    [Test]
    public void TreasuresWorthMoreThan100() =>
        Assert.That(
            Treasures.Where(t => t.Value > 100).Select(t => t.Name),
            Is.EqualTo(new[] { "Rubis", "Couronne", "Sceptre" })
        );

    [Test]
    public void UnbrokenWeaponsLighterThan5Kg() =>
        Assert.That(
            Weapons.Where(w => !w.IsBroken && w.Weight < 5).Select(w => w.Name),
            Is.EqualTo(new[] { "Épée", "Dague" })
        );

    [Test]
    public void BeneficialPotionsWithAtLeast2Doses() =>
        Assert.That(
            Potions.Where(p => !p.IsHarmful && p.Doses >= 2).Select(p => p.Kind),
            Is.EqualTo(new[] { PotionKind.Healing, PotionKind.Speed })
        );
    #endregion

    #region Projection
    [Test]
    public void TreasureNames() =>
        Assert.That(
            Treasures.Select(t => t.Name),
            Is.EqualTo(new[] { "Rubis", "Couronne", "Pièce d'or", "Pièce d'or", "Saphir", "Sceptre" })
        );

    [Test]
    public void LegendaryTreasuresAsAnonymousObjects() =>
        Assert.That(
            Treasures
                .Where(t => t.Rarity == TreasureRarity.Legendary)
                .Select(t => new { t.Name, t.Value }),
            Is.EqualTo(new[]
            {
                new { Name = "Couronne", Value = 1200 },
                new { Name = "Sceptre", Value = 900 }
            })
        );

    [Test]
    public void AllItemsOfSeveralInventories()
    {
        var diamond = new Treasure("Diamant", 500, TreasureRarity.Legendary);
        var inventories = new List<MyInventory> { _inventory, NewInventory(new Key(), diamond) };

        var all = inventories.SelectMany(inventory => inventory.Items).ToList();

        using var scope = Assert.EnterMultipleScope();

        Assert.That(all, Has.Count.EqualTo(17));
        Assert.That(all.Last(), Is.SameAs(diamond));
    }

    [Test]
    public void DistinctItemTypeNames() =>
        Assert.That(
            Items.Select(i => i.GetType().Name).Distinct(),
            Is.EqualTo(new[] { "Treasure", "Potion", "Weapon", "Key" })
        );
    #endregion

    #region Sorting
    [Test]
    public void TreasuresByDescendingValue() =>
        Assert.That(
            Treasures.OrderByDescending(t => t.Value).Select(t => t.Value),
            Is.EqualTo(new[] { 1200, 900, 250, 80, 15, 10 })
        );

    [Test]
    public void TreasuresByRarityThenName() =>
        Assert.That(
            Treasures.OrderBy(t => t.Rarity).ThenBy(t => t.Name).Select(t => t.Name),
            Is.EqualTo(new[] { "Pièce d'or", "Pièce d'or", "Saphir", "Rubis", "Couronne", "Sceptre" })
        );

    [Test]
    public void WeaponsByDescendingDamageThenDurability() =>
        Assert.That(
            Weapons.OrderByDescending(w => w.Damage).ThenBy(w => w.Durability).Select(w => w.Name),
            Is.EqualTo(new[] { "Hache", "Épée", "Dague" })
        );

    [Test]
    public void Top3MostValuableTreasures() =>
        Assert.That(
            Treasures.OrderByDescending(t => t.Value).Take(3).Select(t => t.Name),
            Is.EqualTo(new[] { "Couronne", "Sceptre", "Rubis" })
        );

    [Test]
    public void SecondLightestWeapon() =>
        Assert.That(
            Weapons.OrderBy(w => w.Weight).Skip(1).First().Name,
            Is.EqualTo("Épée")
        );
    #endregion

    #region Aggregation
    [Test]
    public void CountPerCategory()
    {
        using var scope = Assert.EnterMultipleScope();

        Assert.That(Items.Count(i => i is Treasure), Is.EqualTo(6));
        Assert.That(Items.Count(i => i is Potion), Is.EqualTo(4));
        Assert.That(Items.Count(i => i is Weapon), Is.EqualTo(3));
    }

    [Test]
    public void TotalTreasureValue() =>
        Assert.That(Treasures.Sum(t => t.Value), Is.EqualTo(2455));
    
    private static double AverageCommonValue(IEnumerable<ICollectable> items) =>
        items.OfType<Treasure>()
            .Where(t => t.Rarity == TreasureRarity.Common)
            .Select(t => (double)t.Value)
            .DefaultIfEmpty(0)
            .Average();

    [Test]
    public void AverageValueOfCommonTreasures() =>
        Assert.That(AverageCommonValue(Items), Is.EqualTo(35));

    [Test]
    public void AverageValueOfCommonTreasuresWithoutAnyIsZero() =>
        Assert.That(AverageCommonValue(NewInventory(new Key()).Items), Is.Zero);

    [Test]
    public void HeaviestWeaponWeightAndLeastDamagedWeaponName()
    {
        using var scope = Assert.EnterMultipleScope();

        Assert.That(Weapons.Max(w => w.Weight), Is.EqualTo(6.0));
        Assert.That(Weapons.MaxBy(w => w.Durability)!.Name, Is.EqualTo("Dague"));
    }

    [Test]
    public void TotalDosesOfBeneficialPotions() =>
        Assert.That(Potions.Where(p => !p.IsHarmful).Sum(p => p.Doses), Is.EqualTo(6));

    [Test]
    public void TreasureNamesJoinedWithAggregate()
    {
        var names = Treasures.Select(t => t.Name).ToList();

        var aggregated = names.Aggregate((joined, name) => $"{joined}, {name}");

        using var scope = Assert.EnterMultipleScope();

        Assert.That(aggregated, Is.EqualTo("Rubis, Couronne, Pièce d'or, Pièce d'or, Saphir, Sceptre"));
        Assert.That(aggregated, Is.EqualTo(string.Join(", ", names)));
    }
    #endregion

    #region Grouping
    [Test]
    public void TreasureCountPerRarity() =>
        Assert.That(
            Treasures.ToLookup(t => t.Rarity).Select(g => (g.Key, Count: g.Count())),
            Is.EqualTo(new[]
            {
                (TreasureRarity.Rare, 1),
                (TreasureRarity.Legendary, 2),
                (TreasureRarity.Common, 3)
            })
        );

    [Test]
    public void MaxPowerPerPotionKind() =>
        Assert.That(
            Potions.GroupBy(p => p.Kind).ToDictionary(g => g.Key, g => g.Max(p => p.Power)),
            Is.EqualTo(new Dictionary<PotionKind, int>
            {
                [PotionKind.Healing] = 5,
                [PotionKind.Strength] = 7,
                [PotionKind.Speed] = 4,
                [PotionKind.Poison] = 9
            })
        );

    [Test]
    public void ItemCountPerType() =>
        Assert.That(
            Items.GroupBy(i => i.GetType()).ToDictionary(g => g.Key, g => g.Count()),
            Is.EqualTo(new Dictionary<Type, int>
            {
                [typeof(Treasure)] = 6,
                [typeof(Potion)] = 4,
                [typeof(Weapon)] = 3,
                [typeof(Key)] = 2
            })
        );

    [Test]
    public void TreasureNamesAppearingSeveralTimes() =>
        Assert.That(
            Treasures.GroupBy(t => t.Name).Where(g => g.Count() > 1).Select(g => g.Key),
            Is.EqualTo(new[] { "Pièce d'or" })
        );

    [Test]
    public void TotalValuePerRarityByDescendingValue() =>
        Assert.That(
            Treasures
                .GroupBy(t => t.Rarity)
                .Select(g => (Rarity: g.Key, Total: g.Sum(t => t.Value)))
                .OrderByDescending(r => r.Total),
            Is.EqualTo(new[]
            {
                (TreasureRarity.Legendary, 2100),
                (TreasureRarity.Rare, 250),
                (TreasureRarity.Common, 105)
            })
        );
    #endregion
}
