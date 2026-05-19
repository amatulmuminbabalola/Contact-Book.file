

// public class ContactManager
// {
//     List<Contact> contacts = new List<Contact>();
//     int count = 0;

//     public void CreateContact()
//     {

//         Contact contact = new Contact();

//         Console.Write("Enter Name: ");
//         contact.Name = Console.ReadLine()!;

//         Console.Write("Enter Phone: ");
//         contact.Phone = Console.ReadLine()!;

//         Console.Write("Enter Email: ");
//         contact.Email = Console.ReadLine()!;

//         contacts.Add(contact);

//         Console.WriteLine("Contact added successfully!");
//     }

//     public void ReadContacts()
//     {

//         foreach (var contact in contacts)
//         {
//             Console.WriteLine($"\nName: {contact.Name}");
//             Console.WriteLine($"Phone: {contact.Phone}");
//             Console.WriteLine($"Email: {contact.Email}");
//         }
//     }

//     public void UpdateContact()
//     {
//         Console.Write("Enter name to search: ");
//         string name = Console.ReadLine()!;

//         var found = contacts.Find(c => c.Name.ToLower() == name.ToLower());

//         if (found != null)
//         {
//             Console.WriteLine($"Found: {found.Name}, {found.Phone}, {found.Email}");
//         }
//         else
//         {
//             Console.WriteLine("Contact not found.");
//         }
//     }

//     public void DeleteContact()
//     {
//         Console.Write("Enter name to delete: ");
//         string name = Console.ReadLine()!;

//         var contact = contacts.Find(c => c.Name.ToLower() == name.ToLower());

//         if (contact != null)
//         {
//             contacts.Remove(contact);
//             Console.WriteLine("Deleted successfully.");
//         }
//         else
//         {
//             Console.WriteLine("Contact not found.");
//         }
//     }

// }


public class ContactManager : IContactManager
{
    private List<Contact> contacts = new List<Contact>();
    private string filePath = "contacts.txt";

    public void Add(Contact contact)
    {
        contacts.Add(contact);
        Save();
        Console.WriteLine("Phone number added successfully!");


    }

    public List<Contact> GetAll()
    {
        return contacts;
    }

    public void Update(string name)
    {
        var contact = contacts.Find(c => c.Name.ToLower() == name.ToLower());

        if (contact != null)
        {
            Console.Write("New Name");
            string newName = Console.ReadLine()!;
            if (!string.IsNullOrWhiteSpace(newName))
            {
                contact.Name = newName;
            }

            Console.Write("New Phone: ");
            contact.Phone = Console.ReadLine()!;

            Console.Write("New Email: ");
            contact.Email = Console.ReadLine()!;

            Save();
            Console.WriteLine("Updated successfully!");
        }
        else
        {
            Console.WriteLine("Contact not found.");
        }
    }

    public void Delete(string name)
    {
        var contact = contacts.Find(contact => contact.Name.ToLower() == name.ToLower());

        if (contact != null)
        {
            contacts.Remove(contact);
            Save();
            Console.WriteLine("Deleted successfully!");
        }
        else
        {
            Console.WriteLine("Contact not found.");
        }
    }

    public void Save()
    {
        List<string> lines = new List<string>();

        foreach (var contact in contacts)
        {
            lines.Add(contact.ToString());
        }

        File.WriteAllLines(filePath, lines);
    }

    public void Load(string line)
    {
        // if (!File.Exists(filePath)) return;

        var contact = Contact.FromString(line);
        if (contact != null)
        {
            contacts.Add(contact);
        }

        // var lines = File.ReadAllLines(filePath);

        // foreach (var line in lines)
        // {
        //     contacts.Add(Contact.FromString(line));
        // }
    }

    public void AddContact(Contact contact)
    {
        contacts.Add(contact);
    }

    public List<Contact> GetAllContacts()
    {
        return contacts;
    }

    public void SaveToFile()
    {

        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (var contact in contacts)
            {
                writer.WriteLine(contact.ToString());
            }
        }
    }
    public void LoadFromFile()
    {
        if (File.Exists(filePath))
        {

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                contacts.Add(Contact.FromString(line));
            }
        }

    }

    public void AddBulkContacts(List<Contact> newContacts)
    {
        contacts.AddRange(newContacts);
        Save();

        Console.WriteLine("Bulk contacts added successfully!");
    }

    public Contact ViewContactById(int id)
    {
        return contacts.FirstOrDefault(c => c.Id == id)!;
    }


    public void UpdateById(int id)
    {
        var contact = contacts.FirstOrDefault(c => c.Id == id);

        if (contact != null)
        {
            Console.Write("New Name: ");
            contact.Name = Console.ReadLine()!;

            Console.Write("New Phone: ");
            contact.Phone = Console.ReadLine()!;

            Console.Write("New Email: ");
            contact.Email = Console.ReadLine()!;

            SaveToFile();

            Console.WriteLine("Updated successfully!");
        }
        else
        {
            Console.WriteLine("Contact not found!");
        }
    }

    public void DeleteById(int id)
    {
        var contact = contacts.FirstOrDefault(c => c.Id == id);

        if (contact != null)
        {
            contacts.Remove(contact);

            SaveToFile();

            Console.WriteLine("Deleted successfully!");
        }
        else
        {
            Console.WriteLine("Contact not found!");
        }
    }

    public Contact CreateContact()
    {
        throw new NotImplementedException();
    }
}

