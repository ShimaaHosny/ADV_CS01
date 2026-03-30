namespace ADV_Cs01
{
    public class Cache<TKey, TValue>
    {
        private class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime Expiration { get; set; }
        }
        private readonly Dictionary<TKey, CacheItem> _items = new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, int expirationSeconds = 0)
        {
            DateTime expiration = expirationSeconds > 0
                ? DateTime.Now.AddSeconds(expirationSeconds)
                : DateTime.MaxValue;

            _items[key] = new CacheItem
            {
                Value = value,
                Expiration = expiration
            };
        }
        public TValue Get(TKey key)
        {
            if (_items.TryGetValue(key, out CacheItem item))
            {
                if (DateTime.Now <= item.Expiration)
                    return item.Value;

                _items.Remove(key);
            }

            return default(TValue);
        }

        public bool Remove(TKey key)
        {
            return _items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (_items.TryGetValue(key, out CacheItem item))
            {
                if (DateTime.Now <= item.Expiration)
                    return true;

                _items.Remove(key); 
            }

            return false;
        }

        public void Clear()
        {
            _items.Clear();
        }
    }
}
