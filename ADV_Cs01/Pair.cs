namespace ADV_Cs01
{
    public class Pair<TKey,TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key,TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    public struct ItemStruct<T> where T : struct
    {

        private readonly List<T> _items = new List<T>();

        public ItemStruct()
        {
        }

        public void Add(T item)
        {
            _items.Add(item);
        }
        public T GetItem(int index)
        {
            if (index < 0 || index >= _items.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Index out of range");

            return _items[index];
        }
    }
}
