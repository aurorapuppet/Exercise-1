# Library Management System

This project is a simple library management system implemented in C#. It demonstrates the principles of Object-Oriented Programming (OOP) through various classes and their interactions.

## Project Structure

- **Program.cs**: The entry point of the application. It creates a `LibraryManager` object, adds items, registers members, and calls relevant methods to display the catalog and handle borrowing logic.
  
- **LibraryItem.cs**: Defines the `LibraryItem` class, which includes an `ItemType` enum (with constants for Novels, Magazine, and TextBook), and private read-only members `id` and `title`. It has a constructor for initialization and declares a `GetDetails` method for subclasses to implement.

- **Novel.cs**: Defines the `Novel` class, inheriting from `LibraryItem`. It includes a private read-only member `author`, initialized in the constructor. Implements the `GetDetails` method to return the title and author information.

- **Magazine.cs**: Defines the `Magazine` class, inheriting from `LibraryItem`. It includes a private member `IssueNumber` (integer), initialized in the constructor. Implements the `GetDetails` method to return the title and issue number information.

- **TextBook.cs**: Defines the `TextBook` class, inheriting from `LibraryItem`. It includes a private member `Publisher` (string), initialized in the constructor. Implements the `GetDetails` method to return the title and publisher information.

- **Member.cs**: Defines the `Member` class, representing a user of the library. It includes a private read-only member `name` and a private list `borrowedItems` (of type `LibraryItem`). Provides methods for borrowing, returning items, and retrieving the list of borrowed items.

- **LibraryManager.cs**: Defines the `LibraryManager` class, which manages all functionalities of the library system. It includes a private list `catalog` (of type `LibraryItem`) and a private list `members` (of type `Member`). Provides methods for adding items, registering members, displaying the catalog, and finding items or members.

- **LibrarySystem.csproj**: The project configuration file, containing dependencies and compilation settings.

## Usage

1. Clone the repository.
2. Navigate to the project directory.
3. Run the application using the command line or your preferred IDE.
4. Follow the prompts to interact with the library management system.

This project serves as a demonstration of OOP concepts and can be extended with additional features as needed.