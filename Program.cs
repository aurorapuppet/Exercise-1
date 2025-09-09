using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        LibraryManager library = new LibraryManager();

        // Adding items to the library
        Novel novel1 = new Novel(1, "The Great Gatsby", "F. Scott Fitzgerald");
        Novel novel2 = new Novel(2, "1984", "George Orwell");
        Magazine magazine1 = new Magazine(3, "National Geographic", 2023);
        TextBook textbook1 = new TextBook(4, "Introduction to Algorithms", "MIT Press");

        library.AddItem(novel1);
        library.AddItem(novel2);
        library.AddItem(magazine1);
        library.AddItem(textbook1);

        // Registering members
        Member alice = new Member("Alice");
        Member bob = new Member("Bob");

        library.RegisterMember(alice);
        library.RegisterMember(bob);

        // Show catalog
        library.ShowCatalog();

        // Borrowing items
        LibraryItem? item = library.FindItemById(1);
        if (item != null) alice.BorrowItem(item);

        item = library.FindItemById(2);
        if (item != null) alice.BorrowItem(item);

        item = library.FindItemById(3);
        if (item != null) alice.BorrowItem(item);

        // Attempt to borrow a fourth item
        Novel novel3 = new Novel(5, "To Kill a Mockingbird", "Harper Lee");
        alice.BorrowItem(novel3); // Should display a message about borrowing limit

        // Display borrowed items
        Console.WriteLine("Alice's borrowed items:");
        foreach (var borrowedItem in alice.GetBorrowedItems())
        {
            Console.WriteLine(borrowedItem.GetDetails());
        }
    }
}