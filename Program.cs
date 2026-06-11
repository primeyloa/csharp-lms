using Spectre.Console;

var menuChoices = new String[3] { "View Books", "Add Book", "Delete Book" };

//var choice = AnsiConsole.Prompt(
//    new SelectionPrompt<string>()
//    .Title("What do you want to do next?")
//    .AddChoices(menuChoices)
//    );


var books = new List<string> {"The Great Gatsby", "To Kill a Mockingbird", "1984", "Pride and Prejudice", "The Catcher in the Rye", "The Hobbit", "Moby-Dick", "War and Peace", "The Odyssey", "The Lord of the Rings", "Jane Eyre", "Animal Farm", "Brave New World", "The Chronicles of Narnia", "The Diary of a Young Girl", "The Alchemist", "Wuthering Heights", "Fahrenheit 451", "Catch-22", "The Hitchhiker's Guide to the Galaxy" };

while (true)
{
    Console.Clear();

    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
        .Title("What do you want to do next?")
        .AddChoices(menuChoices)
        );

    switch (choice)
    {
        case "View Books":
            // some code
            AnsiConsole.MarkupLine("[yellow]List of Books:[/]");

            //printing each book to the console with a loop
            foreach (var book in books) 
            {
                AnsiConsole.MarkupLine($"- [Cyan]{book}[/]");
            }

            AnsiConsole.MarkupLine("Press any key to continue");
            Console.ReadKey();
            break;

        case "Add Book":
            // some code
            var title = AnsiConsole.Ask<string>("Enter the [green]title[/] of the book to add:");

            //checking to avoid duplication
            if (books.Contains(title))
            {
                AnsiConsole.MarkupLine("[red]This book already exists.[/]");
            }
            else
            {
                books.Add(title);
                AnsiConsole.MarkupLine("[green]Book added successfully![/]");
            }

            AnsiConsole.MarkupLine("Press any key to continue");
            Console.ReadKey();
            break;

        case "Delete Book":
            //some code
            if (books.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No books available to delete.[/]");
                Console.ReadKey();
                return;
            }

            //Showing a list of books and letting user choose

            var bookToDelete = AnsiConsole.Prompt
                (
                    new SelectionPrompt<string>()
                    .Title("Select a [red]book[/] to delete:")
                    .AddChoices(books)
                );

            if (books.Remove(bookToDelete))
            {
                AnsiConsole.MarkupLine("[red]Book deleted successfully![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Book not found[/]");
            }
            AnsiConsole.MarkupLine("Press any key to continue.");
            Console.ReadKey();

            break;
    }
}