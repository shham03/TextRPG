namespace TextRPG.Scripts;

public class Inventory
{
    public List<Item> items { get; private set; }

    public Inventory()
    {
        items = new List<Item>();
    }

    public void AddItem(Item item)
    {
        items.Add(item);
    }

    public void RemoveItem(Item item)
    {
        items.Remove(item);
    }

    public void RemoveItem(int index)
    {
        items.RemoveAt(index);
    }
}