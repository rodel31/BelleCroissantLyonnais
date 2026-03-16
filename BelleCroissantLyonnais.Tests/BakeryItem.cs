public class BakeryItem
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public DateTime ExpirationDate { get; set; }

    public BakeryItem(string name, decimal price, int quantity, DateTime expirationDate)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
        ExpirationDate = expirationDate;
    }

    public bool IsExpired() => ExpirationDate < DateTime.Today;
}

// BakeryInventory.cs
public class BakeryInventory
{
    private readonly List<BakeryItem> _items = new();

    public void AddItem(BakeryItem item) => _items.Add(item);

    public void RemoveItems(string name)
    {
        var toRemove = _items.Where(i => i.Name == name).ToList();
        foreach (var item in toRemove)
            _items.Remove(item);
    }

    public decimal GetTotalValue() =>
        _items.Sum(i => i.Price * i.Quantity);

    public IReadOnlyList<BakeryItem> GetItems() => _items.AsReadOnly();
}

// Tests/BakeryTests.cs
[TestFixture]
public class BakeryItemTests
{
    [Test]
    public void BakeryItem_Properties_AreSetCorrectly()
    {
        var item = new BakeryItem("Croissant", 4.32m, 10, DateTime.Today.AddDays(3));
        Assert.That(item.Name, Is.EqualTo("Croissant"));
        Assert.That(item.Price, Is.EqualTo(4.32m));
        Assert.That(item.Quantity, Is.EqualTo(10));
    }

    [Test]
    public void IsExpired_ReturnsFalse_WhenNotExpired()
    {
        var item = new BakeryItem("Baguette", 6.17m, 5, DateTime.Today.AddDays(1));
        Assert.That(item.IsExpired(), Is.False);
    }

    [Test]
    public void IsExpired_ReturnsTrue_WhenExpired()
    {
        var item = new BakeryItem("Eclair", 2.83m, 3, DateTime.Today.AddDays(-1));
        Assert.That(item.IsExpired(), Is.True);
    }
}

[TestFixture]
public class BakeryInventoryTests
{
    private BakeryInventory _inventory = new();

    [SetUp]
    public void Setup() => _inventory = new BakeryInventory();

    [Test]
    public void AddItem_IncreasesCount()
    {
        _inventory.AddItem(new BakeryItem("Croissant", 4.32m, 10, DateTime.Today.AddDays(3)));
        Assert.That(_inventory.GetItems().Count, Is.EqualTo(1));
    }

    [Test]
    public void RemoveItems_RemovesByName()
    {
        _inventory.AddItem(new BakeryItem("Croissant", 4.32m, 5, DateTime.Today.AddDays(3)));
        _inventory.AddItem(new BakeryItem("Baguette", 6.17m, 2, DateTime.Today.AddDays(1)));
        _inventory.RemoveItems("Croissant");
        Assert.That(_inventory.GetItems().Any(i => i.Name == "Croissant"), Is.False);
    }

    [Test]
    public void RemoveItems_DoesNotThrow_WhenItemNotFound()
    {
        Assert.DoesNotThrow(() => _inventory.RemoveItems("NonExistent"));
    }

    [Test]
    public void GetTotalValue_CalculatesCorrectly()
    {
        _inventory.AddItem(new BakeryItem("Croissant", 4.00m, 3, DateTime.Today.AddDays(3)));
        _inventory.AddItem(new BakeryItem("Baguette", 5.00m, 2, DateTime.Today.AddDays(1)));
        Assert.That(_inventory.GetTotalValue(), Is.EqualTo(22.00m));
    }
}
