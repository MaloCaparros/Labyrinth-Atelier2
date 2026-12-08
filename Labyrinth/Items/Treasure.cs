namespace Labyrinth.Items
{
    /// <summary>
    /// A valuable item to pick up in the labyrinth.
    /// </summary>
    public class Treasure : ICollectable
    {
        /// <summary>
        /// Creates a treasure.
        /// </summary>
        /// <param name="name">Name of the treasure (ex: "Rubis", "Couronne", "Pièce d'or").</param>
        /// <param name="value">Value in gold coins, strictly positive.</param>
        /// <param name="rarity">Rarity of the treasure.</param>
        /// <exception cref="ArgumentException">The name is empty or the value is negative or zero.</exception>
        public Treasure(string name, int value, TreasureRarity rarity)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);

            Name = name;
            Value = value;
            Rarity = rarity;
        }

        /// <summary>
        /// Name of the treasure.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Value of the treasure in gold coins (strictly positive).
        /// </summary>
        public int Value { get; }

        /// <summary>
        /// Rarity of the treasure.
        /// </summary>
        public TreasureRarity Rarity { get; }

        public override string ToString() => $"Treasure {Name} ({Rarity}, {Value} or)";
    }
}
