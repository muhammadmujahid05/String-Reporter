using System;

class Program
{
    static void Main()
    {
        // Read a full name and city
        Console.Write("Full name: ");
        string? fullNameIn = Console.ReadLine();

        Console.Write("City: ");
        string? cityIn = Console.ReadLine();

        // Validate input
        if (string.IsNullOrWhiteSpace(fullNameIn) || string.IsNullOrWhiteSpace(cityIn))
        {
            Console.WriteLine("Both name and city are required.");
            return;
        }

        string fullName = fullNameIn.Trim();
        string city = cityIn.Trim();

        // Split name by spaces
        string[] parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // Get initials
        char firstInitial = char.ToUpperInvariant(parts[0][0]);
        char lastInitial = (parts.Length > 1) ? char.ToUpperInvariant(parts[^1][0]) : '_';
        string initials = (lastInitial == '_') ? $"{firstInitial}." : $"{firstInitial}.{lastInitial}.";

        // Name length (including spaces)
        int nameLength = fullName.Length;

        // ID string: CITY_INITIALS_LEN
        string id = $"{city.ToUpperInvariant()}_{firstInitial}{(lastInitial == '_' ? "" : lastInitial)}_{nameLength}";

        // Output
        Console.WriteLine($"Hello, {fullName} ({initials}) from {city}");
        Console.WriteLine($"Name length: {nameLength}");
        Console.WriteLine($"ID: {id}");
    }
}
