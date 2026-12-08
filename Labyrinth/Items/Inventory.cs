namespace Labyrinth.Items
{
    /// <summary>
    /// Inventory of collectable items for rooms and players.
    /// </summary>
    /// <param name="item">Optional initial item in the inventory.</param>
    public abstract class Inventory(ICollectable? item = null)
    {
        /// <summary>
        /// True if the inventory contains at least one item, false otherwise.
        /// </summary>
        public bool HasItems => _items.Count > 0;

        /// <summary>
        /// Gets the types of the items in the inventory, in the order they are stored.
        /// </summary>
        public IEnumerable<Type> ItemTypes => _items.Select(item => item.GetType());

        /// <summary>
        /// Places an item in the inventory, removing it from another one.
        /// </summary>
        /// <param name="from">The inventory from which the item is taken. The item is removed from this inventory.</param>
        /// <param name="nth">Index of the item to take in the source inventory (0 for the first one).</param>
        /// <exception cref="InvalidOperationException">Thrown if the source inventory has no item (check with <see cref="HasItems"/>).</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="nth"/> is not a valid index in the source inventory.</exception>
        public void MoveItemFrom(Inventory from, int nth = 0)
        {
            if (!from.HasItems)
            {
                throw new InvalidOperationException("No item to take from the source inventory");
            }
            ArgumentOutOfRangeException.ThrowIfNegative(nth);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(nth, from._items.Count);

            var item = from._items[nth];

            from._items.RemoveAt(nth);
            _items.Add(item);
        }

        /// <summary>
        /// Swaps the whole content of this inventory with the content of another one.
        /// </summary>
        /// <param name="other">The inventory to swap the items with.</param>
        public void SwapItems(Inventory other) =>
            (_items, other._items) = (other._items, _items);

        protected List<ICollectable> _items = item is null ? [] : [item];
    }
}
