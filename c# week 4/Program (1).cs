using LibraryManagementExtended.Services;
using LibraryManagementExtended.Model;
using LibraryManagementExtended.Utils;
using LibraryManagementExtended.CustomException;

class Program
{
    private static LibraryService library;

    static void Main()
    {
        library = new LibraryService();
        bool exit = false;

        Console.WriteLine("===================================");
        Console.WriteLine("     LIBRARY MANAGEMENT SYSTEM     ");
        Console.WriteLine("===================================");

        while (!exit)
        {
            DisplayMenu();
            exit = HandleMenuChoice(Console.ReadLine());
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\nPlease choose an option:");
        Console.WriteLine("1  - Add Book");
        Console.WriteLine("2  - Add Magazine");
        Console.WriteLine("3  - Add Newspaper");
        Console.WriteLine("4  - Remove Item");
        Console.WriteLine("5  - List Items");
        Console.WriteLine("6  - Search by Title");
        Console.WriteLine("7  - Search by Author");
        Console.WriteLine("8  - Sort by Title");
        Console.WriteLine("9  - Sort by Author");
        Console.WriteLine("10 - Sort by Year");
        Console.WriteLine("0  - Exit");
        Console.Write("Enter your choice: ");
    }

    static bool HandleMenuChoice(string c)
    {
        try
        {
            switch (c)
            {
                case "1": AddBook(); break;
                case "2": AddMagazine(); break;
                case "3": AddNewspaper(); break;
                case "4": library.RemoveItem(Helpers.GetInput("Title: ")); break;
                case "5": library.DisplayAllItems(); break;
                case "6": library.SearchByTitle(Helpers.GetInput("Title: ")); break;
                case "7": library.SearchByAuthor(Helpers.GetInput("Author: ")); break;
                case "8": library.SortByTitle(); break;
                case "9": library.SortByAuthor(); break;
                case "10": library.SortByYear(); break;
                case "0":
                    Console.WriteLine("Exiting Library Management System...");
                    return true;
                default:
                    Console.WriteLine("Invalid choice! Please enter a valid option.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        return false;
    }

    static void AddBook() => library.AddItem(new Book
    {
        Title = Helpers.GetInput("Title: "),
        Publisher = Helpers.GetInput("Publisher: "),
        PublicationYear = int.Parse(Helpers.GetInput("Year: ")),
        Author = Helpers.GetInput("Author: ")
    });

    static void AddMagazine() => library.AddItem(new Magazine
    {
        Title = Helpers.GetInput("Title: "),
        Publisher = Helpers.GetInput("Publisher: "),
        PublicationYear = int.Parse(Helpers.GetInput("Year: ")),
        IssueNumber = int.Parse(Helpers.GetInput("Issue Number: "))
    });

    static void AddNewspaper() => library.AddItem(new Newspaper
    {
        Title = Helpers.GetInput("Title: "),
        Publisher = Helpers.GetInput("Publisher: "),
        PublicationYear = int.Parse(Helpers.GetInput("Year: ")),
        Editor = Helpers.GetInput("Editor: ")
    });
}
