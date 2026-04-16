// ============================================================
//  CUSTOM HASH TABLE
// ============================================================

using System;
using System.Collections.Generic;
using EventMS.Models;

namespace EventMS.DataStructures
{
    // Internal node for separate chaining
    public class HashNode<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }
        public HashNode<TKey, TValue> Next { get; set; }

        public HashNode(TKey key, TValue value)
        {
            Key = key;
            Value = value;
            Next = null;
        }
    }

    public class CustomHashTable<TKey, TValue>
    {
        private HashNode<TKey, TValue>[] _buckets;
        private int _capacity;
        private int _count;
        private const double LOAD_FACTOR_THRESHOLD = 0.75;

        public int Count => _count;

        public CustomHashTable(int initialCapacity = 16)
        {
            _capacity = initialCapacity;
            _buckets = new HashNode<TKey, TValue>[_capacity];
            _count = 0;
        }

        // Custom polynomial hash function
        private int HashFunction(TKey key)
        {
            if (key == null) return 0;

            string keyStr = key.ToString().ToLower();
            int hash = 0;
            int prime = 31;

            for (int i = 0; i < keyStr.Length; i++)
            {
                // Polynomial rolling hash: hash = hash * prime + char
                hash = (hash * prime + keyStr[i]) & int.MaxValue;
            }

            return Math.Abs(hash) % _capacity;
        }

        // Insert or update a key-value pair
        public void Insert(TKey key, TValue value)
        {
            if (key == null)
                throw new ArgumentNullException("key", "Key cannot be null");

            // Check load factor before inserting — resize if needed
            double loadFactor = (double)(_count + 1) / _capacity;
            if (loadFactor >= LOAD_FACTOR_THRESHOLD)
                Resize();

            int index = HashFunction(key);
            HashNode<TKey, TValue> current = _buckets[index];

            // Walk the chain to find existing key
            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    current.Value = value;   // update existing
                    return;
                }
                current = current.Next;
            }

            // Not found — insert at head of chain (O(1))
            HashNode<TKey, TValue> newNode = new HashNode<TKey, TValue>(key, value);
            newNode.Next = _buckets[index];
            _buckets[index] = newNode;
            _count++;
        }

        // Search by exact key
        public TValue Search(TKey key)
        {
            if (key == null) return default(TValue);

            int index = HashFunction(key);
            HashNode<TKey, TValue> current = _buckets[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                    return current.Value;
                current = current.Next;
            }

            return default(TValue);   // not found
        }

        // Check if key exists
        public bool ContainsKey(TKey key)
        {
            return !EqualityComparer<TValue>.Default.Equals(Search(key), default(TValue));
        }

        // Delete by key
        public bool Delete(TKey key)
        {
            if (key == null) return false;

            int index = HashFunction(key);
            HashNode<TKey, TValue> current = _buckets[index];
            HashNode<TKey, TValue> previous = null;

            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    if (previous == null)
                        _buckets[index] = current.Next;   // remove head
                    else
                        previous.Next = current.Next;     // bypass node

                    _count--;
                    return true;
                }
                previous = current;
                current = current.Next;
            }

            return false;   // key not found
        }

        // Partial/substring search — returns all matching values
        // This is used for the event search bar (user types partial name)
        // Time complexity: O(n) — must scan all buckets
        public List<TValue> SearchPartial(string partialKey)
        {
            List<TValue> results = new List<TValue>();
            string lowerKey = partialKey.ToLower().Trim();

            for (int i = 0; i < _capacity; i++)
            {
                HashNode<TKey, TValue> current = _buckets[i];
                while (current != null)
                {
                    if (current.Key.ToString().ToLower().Contains(lowerKey))
                        results.Add(current.Value);
                    current = current.Next;
                }
            }

            return results;
        }

        // Retrieve all values (for listing all events)
        public List<TValue> GetAllValues()
        {
            List<TValue> all = new List<TValue>();
            for (int i = 0; i < _capacity; i++)
            {
                HashNode<TKey, TValue> current = _buckets[i];
                while (current != null)
                {
                    all.Add(current.Value);
                    current = current.Next;
                }
            }
            return all;
        }

        // Resize when load factor exceeded — rehash all existing entries
        private void Resize()
        {
            int newCapacity = _capacity * 2;
            HashNode<TKey, TValue>[] newBuckets = new HashNode<TKey, TValue>[newCapacity];
            int oldCapacity = _capacity;
            _capacity = newCapacity;

            for (int i = 0; i < oldCapacity; i++)
            {
                HashNode<TKey, TValue> current = _buckets[i];
                while (current != null)
                {
                    int newIndex = HashFunction(current.Key);
                    HashNode<TKey, TValue> next = current.Next;

                    current.Next = newBuckets[newIndex];
                    newBuckets[newIndex] = current;

                    current = next;
                }
            }

            _buckets = newBuckets;
        }
    }
}
