
// public class ContactBook
// {
//     public void Menu()
//     {
//         bool run = true;
//         ContactManager _contactManager = new ContactManager();

//         while (run)
//         {


//             Console.WriteLine("Welcome to Babcod's Contact Book App.........");
//             Console.WriteLine("\n--- Contact Book ---");
//             Console.WriteLine("1. Add Contact");
//             Console.WriteLine("2. View Contacts");
//             Console.WriteLine("3. Update Contact");
//             Console.WriteLine("4. Delete Contact");
//             Console.WriteLine("5. Exit");
//             int option;

//             while (!int.TryParse(Console.ReadLine(), out option))
//             {
//                 Console.Write("Choose valid option! ");
//             }

//             switch (option)
//             {
//                 case 1:
//                     _contactManager.AddContact();
//                     break;
//                 case 2:
//                     _contactManager.ViewContacts();
//                     break;
//                 case 3:
//                     _contactManager.UpdateContact();
//                     break;
//                 case 4:
//                     _contactManager.DeleteContact();
//                     break;
//                 case 5:
//                     Console.WriteLine("Good Bye! Thank you for using BADCOD APP....");
//                     break;

//                 default:
//                     Console.WriteLine("Invalid option, try again.");
//                     break;
//             }

//         }

//     }
// }





public class App
{
    IContactManager service = new ContactManager();
    public void Run()
    
    {
        service.LoadFromFile();


        while (true)
        {
            Console.WriteLine("\n1. Add");
            Console.WriteLine("2. View");
            Console.WriteLine("3. Update");
            Console.WriteLine("4. Delete");
            Console.WriteLine("5. Exit");

            int choice = int.Parse(Console.ReadLine()!);

            if (choice == 1)
            {
                Contact contact = new Contact();

                Console.Write("Name: ");
                contact.Name = Console.ReadLine()!;

                Console.Write("Phone: ");
                contact.Phone = Console.ReadLine()!;

                Console.Write("Email: ");
                contact.Email = Console.ReadLine()!;

                service.AddContact(contact);
            }
            else if (choice == 2)
            {
                foreach (var contact in service.GetAllContacts())
                {
                    Console.WriteLine($"{contact.Name} - {contact.Phone} - {contact.Email}");
                }
            }
            else if (choice == 3)
            {
                Console.Write("Enter name to update: ");
                string name = Console.ReadLine()!;
                service.Update(name);
            }
            else if (choice == 4)
            {
                Console.Write("Enter name to delete: ");
                string name = Console.ReadLine()!;
                service.Delete(name);
            }
            else if (choice == 5)
            {
                break;
            }
        }
    }
}