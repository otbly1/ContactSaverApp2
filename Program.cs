using System;
using System.IO;//Lets you work with files (File.ReadAllLines, File.WriteAllLines, etc.).
using System.Text.RegularExpressions;
using System.Collections.Generic;//Gives access to List<T>, which you use to store contacts.
using Spectre.Console;

class Contact
{
    public string Name;
    public string Email;
    public string Phone;
}

class Program
{
    static List<Contact> contacts = new List<Contact>();//contacts: A list that stores all the contacts.
    static string filePath;//Stores the path to the file where contacts are saved/loaded

    static void Main()
    {
        AnsiConsole.MarkupLine("[bold green]Welcome to the Contact Manager![/]");

        Console.Write("Enter file path (or press Enter to use default): ");
        string inputPath = Console.ReadLine();
        filePath = string.IsNullOrWhiteSpace(inputPath) ? "contacts.txt" : inputPath;

        LoadContactsFromFile();
        AnsiConsole.MarkupLine($"[blue]File path:[/] {Path.GetFullPath(filePath)}");

        Run();
        SaveContactsToFile();

        AnsiConsole.MarkupLine("[bold red]Goodbye![/]");
    }

    static void Run()
    {
        string input;
        do
        {
            ShowMenu();
            input = Console.ReadLine();
            HandleInput(input);
        } while (input != "5");
    }

    static void ShowMenu()
    {
        AnsiConsole.Write(new Panel("[bold yellow]Choose an option[/]")
            .Border(BoxBorder.Double)
            .Expand());

        AnsiConsole.MarkupLine("[bold cyan]1.[/] Add");
        AnsiConsole.MarkupLine("[bold cyan]2.[/] View");
        AnsiConsole.MarkupLine("[bold cyan]3.[/] Update");
        AnsiConsole.MarkupLine("[bold cyan]4.[/] Delete");
        AnsiConsole.MarkupLine("[bold cyan]5.[/] Exit");
        Console.Write("Your choice: ");
    }

    static void HandleInput(string input)
    {
        switch (input)
        {
            case "1": AddContact(); break;
            case "2": ShowContacts(); break;
            case "3": UpdateContact(); break;
            case "4": DeleteContact(); break;
            case "5": break;
            default: AnsiConsole.MarkupLine("[red]Invalid option.[/]"); break;
        }
    }

    static void AddContact()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();
        Console.Write("Email: ");
        string email = Console.ReadLine();
        Console.Write("Phone: ");
        string phone = Console.ReadLine();

        bool hasError = false;//It is used to keep track if there’s any problem with the email or phone that the user entered.


        if (!IsValidEmail(email))
        {
            AnsiConsole.MarkupLine("[red]Invalid email format.[/]");
            hasError = true;
        }
        if (!IsValidPhone(phone))
        {
            AnsiConsole.MarkupLine("[red]Invalid phone number.[/]");
            hasError = true;
        }

        if (hasError) return;// if any error happened (either in email or phone), then: Stop the function immediately + 'return' exits the current method and doesn’t add or update the contact.

        contacts.Add(new Contact { Name = name, Email = email, Phone = phone });//.Add(...) means "add a new item to the list".
        //Name (uppercase N) → this is the property inside the Contact class.name (lowercase n) → this is the local variable (likely from user input).
        //“Set the Name of the contact object to whatever the user typed (in name)”.
        AnsiConsole.MarkupLine("[green]Contact added![/]");
    }

    static void ShowContacts()
        {
            if (contacts.Count == 0)
        {
            AnsiConsole.MarkupLine("[italic red]No contacts found.[/]");
            return;
        }

        var table = new Table();
        table.AddColumn("[yellow]No.[/]");
        table.AddColumn("[yellow]Name[/]");
        table.AddColumn("[yellow]Email[/]");
        table.AddColumn("[yellow]Phone[/]");

            for (int i = 0; i < contacts.Count; i++)
        {
            var c = contacts[i];
            table.AddRow((i + 1).ToString(), c.Name, c.Email, c.Phone);
        }

        AnsiConsole.Write(table);
        }


    static void UpdateContact()
    {
        ShowContacts();
        int i = GetIndex("Number to update");
        if (i == -1) return;

        var c = contacts[i];
        Console.Write($"Name ({c.Name}): ");
        string name = Console.ReadLine();
        Console.Write($"Email ({c.Email}): ");
        string email = Console.ReadLine();
        Console.Write($"Phone ({c.Phone}): ");
        string phone = Console.ReadLine();

        bool hasError = false;

        if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
        {
            AnsiConsole.MarkupLine("[red]Invalid email.[/]");
            hasError = true;
        }
        if (!string.IsNullOrWhiteSpace(phone) && !IsValidPhone(phone))
        {
            AnsiConsole.MarkupLine("[red]Invalid phone.[/]");
            hasError = true;
        }

        if (hasError) return;

        c.Name = string.IsNullOrWhiteSpace(name) ? c.Name : name;
        c.Email = string.IsNullOrWhiteSpace(email) ? c.Email : email;
        c.Phone = string.IsNullOrWhiteSpace(phone) ? c.Phone : phone;
        AnsiConsole.MarkupLine("[green]Contact updated.[/]");
    }

    static void DeleteContact()
    {
        ShowContacts();
        int i = GetIndex("Number to delete");
        if (i == -1) return;

        contacts.RemoveAt(i);
        AnsiConsole.MarkupLine("[green]Contact deleted.[/]");
    }

    static bool IsValidEmail(string email)
    {
        string pattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";//	A dot (.) — the backslash \ is needed because . has special meaning in regex//$	End of the string (nothing should come after)
        return Regex.IsMatch(email, pattern);
    }

    static bool IsValidPhone(string phone)
    {
        string pattern = @"^(00966|\+966|0)?5\d{8}$"; //^Start of the string//? means: "optional" (zero or one occurrence)
        return Regex.IsMatch(phone, pattern);
    }

    static int GetIndex(string message)
    {
        Console.Write(message + ": ");
        if (int.TryParse(Console.ReadLine(), out int i) && i >= 1 && i <= contacts.Count)
            return i - 1;

        AnsiConsole.MarkupLine("[red]Invalid index.[/]");
        return -1;
    }

    static void LoadContactsFromFile()//Open file → read lines → turn them into Contact objects → store in list.
    {
        if (!File.Exists(filePath)) return;//The program checks if the file exists at the given filePath.


        string[] lines = File.ReadAllLines(filePath);
        foreach (var line in lines)
        {
            var parts = line.Split(';');
            if (parts.Length == 3)
            {
                contacts.Add(new Contact { Name = parts[0], Email = parts[1], Phone = parts[2] });
            }
        }
    }

    static void SaveContactsToFile()//Take contacts from the list → turn them into lines → save in the file.
    {
        string[] lines = new string[contacts.Count];
        for (int i = 0; i < contacts.Count; i++)
        {
            var c = contacts[i];
            lines[i] = $"{c.Name};{c.Email};{c.Phone}";
        }
        File.WriteAllLines(filePath, lines);
    }
}
