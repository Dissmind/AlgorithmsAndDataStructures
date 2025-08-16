using System.ComponentModel;

namespace AlgorithmsAndDataStructures.HashTable;

public class DictionaryDotnet<TKey, TValue>
    where TKey : notnull
{
    private const int DEFAULT_CAPACITY = 3;
    private const double DEFAULT_LOAD_FACTOR = 0.75d;

    private int[] _buckets = Array.Empty<int>();
    private Entry[] _entries = Array.Empty<Entry>();
    
    private readonly IEqualityComparer<TKey> _comparer;
    
    private int _count;
    
    // Head free list
    private int _freeList = -1;
    private int _freeCount;
    
    private int _threshold;
    
    
    /// <summary>
    /// Next: Index next chain element or -1
    /// </summary>
    private struct Entry
    {
        public int HashCode;
        public int Next;
        public TKey Key;
        public TValue Value;
    }


    public DictionaryDotnet(int capacity = DEFAULT_CAPACITY, IEqualityComparer<TKey> comparer = null)
    {
        _comparer = comparer ?? EqualityComparer<TKey>.Default;

        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        if (capacity > 0)
        {
            Initialize(capacity);
        }
    }

    private void Initialize(int capacity)
    {
        _buckets = new int[capacity];
        _entries = new Entry[capacity];
        _freeList = -1;
        _freeCount = 0;
        _count = 0;
        _threshold = (int)(capacity * DEFAULT_LOAD_FACTOR);
    }


    public bool TryGetValue(TKey key, out TValue value)
    {
        int i = FindEntry(key);

        if (i >= 0)
        {
           value = _entries[i].Value;
           return true;
        }
        
        value = default!;
        return false;
    }
    
    public bool TryAdd(TKey key, TValue value) => Insert(key, value, overwriteExisting: false);
    
    public void AddOrSet(TKey key, TValue value) => Insert(key, value, overwriteExisting: true);

    public bool ContainsKey(TKey key) => FindEntry(key) >= 0;
    
    public bool Remove(TKey key)
    {
        if (_buckets.Length == 0)
        {
            return false;
        }
        
        int hash = GetHash(key);
        int bucket = GetBucket(hash);

        int prevBucket = -1;
        
        for (int i = HeadIndex(bucket); i >= 0; i = _entries[i].Next)
        {
            ref Entry entry = ref _entries[i];

            if (entry.HashCode == hash && _comparer.Equals(entry.Key, key))
            {
                if (prevBucket < 0)
                {
                    SaveHead(bucket, entry.Next);
                }
                else
                {
                    _entries[prevBucket].Next = entry.Next;
                }
                
                entry.HashCode = -1;
                // GC save
                entry.Key = default!;
                entry.Value = default!;
                entry.Next = _freeList;
                _freeList = i;
                _freeCount++;
                
                return true;
            }

            prevBucket = i;
        }

        return false;
    }
    
    public int Count => _count - _freeCount;


    public TValue this[TKey key]
    {
        get
        {
            int i = FindEntry(key);
            
            if (i < 0)
            {
                throw new KeyNotFoundException();
            }
            
            return _entries[i].Value;
        }

        set => Insert(key, value, true);
    }
    
    private bool Insert(TKey key, TValue value, bool overwriteExisting=false)
    {
        if (_buckets.Length == 0)
        {
            Initialize(DEFAULT_CAPACITY); 
        }

        int hash = GetHash(key);
        int bucket = GetBucket(hash);

        // search exist
        for (int i = HeadIndex(bucket); i >= 0; i = _entries[i].Next)
        {
            ref Entry entry = ref _entries[i];

            if (entry.HashCode == hash && _comparer.Equals(entry.Key, key))
            {
                if (overwriteExisting)
                {
                    entry.Value = value;
                    return true;
                }
                
                return false;
            }
        }

        int index = GetNewIndex();
        
        
        bool condition = Count + 1 > _threshold;
        
        if (condition || index >= _entries.Length)
        {
            Resize(Math.Max(1, _entries.Length * 2));
            bucket = GetBucket(hash);
        }
        
        ref Entry e = ref _entries[index];
        
        e.HashCode = hash;
        e.Key = key;
        e.Value = value;

        e.Next = HeadIndex(bucket);;
        SaveHead(bucket, index);

        return true;
    }

    private void Resize(int newSize)
    {
        var newBuckets = new int[newSize];
        var newEntries = new Entry[newSize];
        
        Array.Copy(_entries, 0, newEntries, 0, _count);

        for (int i = 0; i < _count; i++)
        {
            if (newEntries[i].HashCode >= 0)
            {
                int b = newEntries[i].HashCode % newSize;
                newEntries[i].Next = newBuckets[b] - 1;
                newBuckets[b] = i + 1;
            }
        }
        
        _buckets = newBuckets;
        _entries = newEntries;
        
        _threshold = (int)(newSize * DEFAULT_LOAD_FACTOR);
    }

    private int FindEntry(TKey key)
    {
        if (_buckets.Length == 0)
        {
            return -1;
        }

        int hash = GetHash(key);
        int bucket = GetBucket(hash);

        for (int i = HeadIndex(bucket); i >= 0; i = _entries[i].Next)
        {
            ref var entry = ref _entries[i];
            
            if (hash == entry.HashCode && _comparer.Equals(entry.Key, key))
            {
                return i;
            }
        }
        
        return -1;
    }


    private int GetNewIndex()
    {
        if (_freeList >= 0)
        {
            int freeIndex = _freeList; 
            
            _freeList = _entries[_freeList].Next;
            _freeCount--;
            
            return freeIndex;
        }

        int newIndex = _count;
        _count++;
        return newIndex;
    }
    
    private int GetHash(TKey key) => _comparer.GetHashCode(key) & 0x7FFFFFFF; 
    private int GetBucket(int hash) => hash % _buckets.Length; 
    
    private int HeadIndex(int bucket) => _buckets[bucket] - 1;
    private void SaveHead(int bucket, int index) => _buckets[bucket] = index + 1;
    private int GetBucketsIndex(int index) => index + 1;
}