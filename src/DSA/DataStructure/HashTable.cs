namespace DSA.DataStructure;

// String-to-string hash table using separate chaining: each bucket keeps the (key, value)
// pairs whose keys hash to it, so colliding keys never overwrite each other.
// The other classic collision strategy is linear probing: on a collision, try the next free slot.
public class HashTable(int size = 100)
{
    private readonly List<(string Key, string Value)>?[] _buckets = new List<(string Key, string Value)>?[size];

    // Adds the key, or replaces its value when it already exists.
    public void Set(string key, string value)
    {
        var bucket = _buckets[Hash(key, _buckets.Length)] ??= [];
        var index = bucket.FindIndex(entry => entry.Key == key);

        if (index >= 0) bucket[index] = (key, value);
        else bucket.Add((key, value));
    }

    // Returns the value stored for key, or null when the key is absent.
    public string? Get(string key)
    {
        var bucket = _buckets[Hash(key, _buckets.Length)];
        if (bucket == null) return null;

        foreach (var entry in bucket)
        {
            if (entry.Key == key) return entry.Value;
        }

        return null;
    }

    // Polynomial rolling hash over (at most) the first 100 characters, mapped into [0, size).
    public static int Hash(string key, int size)
    {
        const int prime = 31;
        var total = 0;

        for (var i = 0; i < Math.Min(key.Length, 100); i++)
        {
            total = (total * prime + key[i]) % size;
        }

        return total;
    }
}
