// using System;
// using System.Collections.Generic;
// using System.IO;

// // MODEL
// public class Contact
// {
//     public string Name { get; set; }
//     public string Phone { get; set; }
//     public string Email { get; set; }

//     public override string ToString()
//     {
//         return $"{Name},{Phone},{Email}";
//     }

//     public static Contact FromString(string line)
//     {
//         var parts = line.Split(',');
//         return new Contact
//         {
//             Name = parts[0],
//             Phone = parts[1],
//             Email = parts[2]
//         };
//     }
// }

// // INTERFACE
// public interface IContactService
// {
//     void Add(Contact contact);
//     List<Contact> GetAll();
//     void Update(string name);
//     void Delete(string name);
//     void Save();
//     void Load();
// }

// // IMPLEMENTATION
// public class ContactService : IContactService
// {
//     private List<Contact> contacts = new List<Contact>();
//     private string filePath = "contacts.txt";

//     public void Add(Contact contact)
//     {
//         contacts.Add(contact);
//         Save();
//     }

//     public List<Contact> GetAll()
//     {
//         return contacts;
//     }

//     public void Update(string name)
//     {
//         var contact = contacts.Find(c => c.Name.ToLower() == name.ToLower());

//         if (contact != null)
//         {
//             Console.Write("New Phone: ");
//             contact.Phone = Console.ReadLine();

//             Console.Write("New Email: ");
//             contact.Email = Console.ReadLine();

//             Save();
//             Console.WriteLine("Updated successfully!");
//         }
//         else
//         {
//             Console.WriteLine("Contact not found.");
//         }
//     }

//     public void Delete(string name)
//     {
//         var contact = contacts.Find(c => c.Name.ToLower() == name.ToLower());

//         if (contact != null)
//         {
//             contacts.Remove(contact);
//             Save();
//             Console.WriteLine("Deleted successfully!");
//         }
//         else
//         {
//             Console.WriteLine("Contact not found.");
//         }
//     }

//     public void Save()
//     {
//         List<string> lines = new List<string>();

//         foreach (var c in contacts)
//         {
//             lines.Add(c.ToString());
//         }

//         File.WriteAllLines(filePath, lines);
//     }

//     public void Load()
//     {
//         if (!File.Exists(filePath)) return;

//         var lines = File.ReadAllLines(filePath);

//         foreach (var line in lines)
//         {
//             contacts.Add(Contact.FromString(line));
//         }
//     }
// }

// // APP (MENU)
// public class App
// {
//     IContactService service = new ContactService();

//     public void Run()
//     {
//         service.Load();

//         while (true)
//         {
//             Console.WriteLine("\n1. Add");
//             Console.WriteLine("2. View");
//             Console.WriteLine("3. Update");
//             Console.WriteLine("4. Delete");
//             Console.WriteLine("5. Exit");

//             int choice = int.Parse(Console.ReadLine());

//             if (choice == 1)
//             {
//                 Contact c = new Contact();

//                 Console.Write("Name: ");
//                 c.Name = Console.ReadLine();

//                 Console.Write("Phone: ");
//                 c.Phone = Console.ReadLine();

//                 Console.Write("Email: ");
//                 c.Email = Console.ReadLine();

//                 service.Add(c);
//             }
//             else if (choice == 2)
//             {
//                 foreach (var c in service.GetAll())
//                 {
//                     Console.WriteLine($"{c.Name} - {c.Phone} - {c.Email}");
//                 }
//             }
//             else if (choice == 3)
//             {
//                 Console.Write("Enter name to update: ");
//                 string name = Console.ReadLine();
//                 service.Update(name);
//             }
//             else if (choice == 4)
//             {
//                 Console.Write("Enter name to delete: ");
//                 string name = Console.ReadLine();
//                 service.Delete(name);
//             }
//             else if (choice == 5)
//             {
//                 break;
//             }
//         }
//     }
// }

// START
// new App().Run();