using System;
using System.Collections.Generic;

interface IInventoryItem
{
    void Show();
}

class Item : IInventoryItem
{
    private string _name;

    public Item(string name)
    {
        _name = name;
    }

    public void Show()
    {
        Console.WriteLine($"Предмет: {_name}");
    }
}

class ItemGroup : IInventoryItem
{
    private string _name;
    private List<IInventoryItem> _items = new List<IInventoryItem>();

    public ItemGroup(string name)
    {
        _name = name;
    }

    public void Add(IInventoryItem item)
    {
        _items.Add(item);
    }

    public void Show()
    {
        Console.WriteLine($"Група: {_name}");

        foreach (var item in _items)
        {
            item.Show();
        }
    }
}