namespace Labyrinth.Items
{
    /// <summary>
    /// A consumable item with various effects.
    /// </summary>
    public class Potion : ICollectable
    {
        /// <summary>
        /// Lowest power of a potion.
        /// </summary>
        public const int MinPower = 1;

        /// <summary>
        /// Highest power of a potion.
        /// </summary>
        public const int MaxPower = 10;

        /// <summary>
        /// Creates a potion.
        /// </summary>
        /// <param name="kind">Kind of effect of the potion.</param>
        /// <param name="power">Power of the potion, between <see cref="MinPower"/> and <see cref="MaxPower"/>.</param>
        /// <param name="doses">Number of doses, at least 1.</param>
        /// <exception cref="ArgumentOutOfRangeException">The power is out of range or there is no dose.</exception>
        public Potion(PotionKind kind, int power, int doses = 1)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(power, MinPower);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(power, MaxPower);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(doses);

            Kind = kind;
            Power = power;
            Doses = doses;
        }

        /// <summary>
        /// Kind of effect of the potion.
        /// </summary>
        public PotionKind Kind { get; }

        /// <summary>
        /// Power of the potion, between <see cref="MinPower"/> and <see cref="MaxPower"/>.
        /// </summary>
        public int Power { get; }

        /// <summary>
        /// Number of remaining doses.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Set to a negative value.</exception>
        public int Doses
        {
            get;
            set
            {
                ArgumentOutOfRangeException.ThrowIfNegative(value);
                field = value;
            }
        }

        /// <summary>
        /// True if the potion is harmful (only <see cref="PotionKind.Poison"/>), false otherwise.
        /// </summary>
        public bool IsHarmful => Kind == PotionKind.Poison;

        /// <summary>
        /// Drinks one dose of the potion.
        /// </summary>
        /// <exception cref="InvalidOperationException">No dose left.</exception>
        public void Drink()
        {
            if (Doses == 0)
            {
                throw new InvalidOperationException("No dose left in the potion.");
            }
            Doses--;
        }

        public override string ToString() => $"Potion {Kind} (puissance {Power}, {Doses} doses)";
    }
}
