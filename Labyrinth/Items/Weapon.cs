using System.Globalization;

namespace Labyrinth.Items
{
    /// <summary>
    /// An offensive equipment, more or less worn out.
    /// </summary>
    public class Weapon : ICollectable
    {
        /// <summary>
        /// Creates a weapon.
        /// </summary>
        /// <param name="name">Name of the weapon.</param>
        /// <param name="damage">Damage dealt, strictly positive.</param>
        /// <param name="durability">Remaining durability, 0 for a broken weapon.</param>
        /// <param name="weight">Weight in kg, strictly positive.</param>
        /// <exception cref="ArgumentException">The name is empty, the damage or weight is negative or zero, or the durability is negative.</exception>
        public Weapon(string name, int damage, int durability, double weight)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);
            ArgumentOutOfRangeException.ThrowIfNegative(durability);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weight);

            Name = name;
            Damage = damage;
            Durability = durability;
            Weight = weight;
        }

        /// <summary>
        /// Name of the weapon.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Damage dealt by the weapon.
        /// </summary>
        public int Damage { get; }

        /// <summary>
        /// Remaining durability, decreased by each <see cref="Use"/>.
        /// </summary>
        public int Durability { get; private set; }

        /// <summary>
        /// Weight of the weapon in kg.
        /// </summary>
        public double Weight { get; }

        /// <summary>
        /// True if the weapon is broken (no durability left), false otherwise.
        /// </summary>
        public bool IsBroken => Durability == 0;

        /// <summary>
        /// Uses the weapon, reducing its durability by 1.
        /// </summary>
        /// <exception cref="InvalidOperationException">The weapon is broken (check with <see cref="IsBroken"/>).</exception>
        public void Use()
        {
            if (IsBroken)
            {
                throw new InvalidOperationException("The weapon is broken.");
            }
            Durability--;
        }

        public override string ToString() =>
            string.Create(CultureInfo.InvariantCulture,
                $"Weapon {Name} ({Damage} dégâts, durabilité {Durability}, {Weight} kg{(IsBroken ? ", cassée" : "")})");
    }
}
