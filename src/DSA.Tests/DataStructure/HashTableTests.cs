using DSA.DataStructure;

namespace DSA.Tests.DataStructure;

public class HashTableTests
{
    [Fact]
    public void Get_MissingKey_ReturnsNull()
    {
        Assert.Null(new HashTable().Get("missing"));
    }

    [Fact]
    public void Set_ThenGet_ReturnsStoredValue()
    {
        var table = new HashTable();
        table.Set("apple", "red");
        table.Set("banana", "yellow");

        Assert.Equal("red", table.Get("apple"));
        Assert.Equal("yellow", table.Get("banana"));
    }

    [Fact]
    public void Set_ExistingKey_ReplacesValue()
    {
        var table = new HashTable();
        table.Set("apple", "red");
        table.Set("apple", "green");

        Assert.Equal("green", table.Get("apple"));
    }

    [Fact]
    public void Get_WhenKeysCollide_ReturnsEachKeysOwnValue()
    {
        var table = new HashTable(size: 1); // every key lands in the same bucket
        table.Set("a", "1");
        table.Set("b", "2");

        Assert.Equal("1", table.Get("a"));
        Assert.Equal("2", table.Get("b"));
        Assert.Null(table.Get("c"));
    }

    [Theory]
    [InlineData("hello", 7)]
    [InlineData("a much longer key that keeps on going", 13)]
    public void Hash_ReturnsIndexInsideTheTable(string key, int size)
    {
        Assert.InRange(HashTable.Hash(key, size), 0, size - 1);
    }
}
