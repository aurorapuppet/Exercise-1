using System;

public class Novel : LibraryItem
{
    private readonly string author;

    public Novel(int id, string title, string author) : base(id, title, ItemType.Novels)
    {
        this.author = author;
    }

    public override string GetDetails()
    {
        return $"Title: {Title}, Author: {author}";
    }
}