using System;
using System.Collections.Generic;

public class Member
{
    private readonly string name;
    private readonly List<LibraryItem> borrowedItems;

    public Member(string name)
    {
        this.name = name;
        this.borrowedItems = new List<LibraryItem>();
    }

    public string Name => name;

    public void BorrowItem(LibraryItem item)
    {
        if (borrowedItems.Count >= 3)
        {
            Console.WriteLine("You cannot borrow more than 3 items.");
            return;
        }

        borrowedItems.Add(item);
        Console.WriteLine($"{item.GetDetails()} has been added to {name}'s list of borrowed items.");
    }

    public void ReturnItem(LibraryItem item)
    {
        if (borrowedItems.Contains(item))
        {
            borrowedItems.Remove(item);
            Console.WriteLine($"{item.GetDetails()} has been successfully returned.");
        }
        else
        {
            Console.WriteLine($"{item.GetDetails()} was not in the list of borrowed items.");
        }
    }

    public List<LibraryItem> GetBorrowedItems()
    {
        return borrowedItems;
    }
}