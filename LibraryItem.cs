using System;

public enum ItemType
{
    Novels,
    Magazine,
    TextBook
}

public class LibraryItem
{
    private readonly int id;
    private readonly string title;
    public ItemType ItemType { get; }

    public int Id => id;
    public string Title => title;

    public LibraryItem(int id, string title, ItemType itemType)
    {
        this.id = id;
        this.title = title;
        ItemType = itemType;
    }

    public virtual string GetDetails()
    {
        return string.Empty; // This method will be implemented in derived classes
    }
}