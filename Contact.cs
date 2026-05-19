using System;
using System.Collections.Generic;
using System.IO;

// MODEL
public class Contact
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }

    public override string ToString()
    {
        return $"{Id},{Name},{Phone},{Email}";
    }

    public static Contact FromString(string line)
    {
        var parts = line.Split(',');

        if (parts.Length != 4)
        {
            Console.WriteLine("Invalid contact format.");
            return null!;
        }

        int id;

        if (!int.TryParse(parts[0], out id))
        {
            Console.WriteLine("Invalid ID format.");
            return null!;
        }

        return new Contact
        {
            Id = id,
            Name = parts[0],
            Phone = parts[1],
            Email = parts[2]
        };
    }
}