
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

    // Helper Method
    public int GetValidNumber(string message)
    {
        int number;

        Console.Write(message);

        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Invalid input! Enter valid number: ");
        }

        return number;
    }

    public void Run()

    {
        service.LoadFromFile();

        Console.WriteLine("Welcome to Mimmie's Contact App.Click Enter to Cotinue");
        Console.ReadLine();
        bool run = true;

        while (true)
        {
            Console.WriteLine("\n1. Add");
            Console.WriteLine("2. View All");
            Console.WriteLine("3. Update");
            Console.WriteLine("4. Delete");
            Console.WriteLine("5. View By Id");
            Console.WriteLine("6. Update By Id");
            Console.WriteLine("7. Delete By Id");
            Console.WriteLine("8. Exit");





            int choice = 0;
            Console.WriteLine("Choose option: ");

            while (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input please try again: ");
            }



            if (choice == 1)
            {
                Contact contact = new Contact();
                int id;
                while (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.Write("Invalid input! Enter valid Id: ");
                }
                contact.Id = id;


                Console.Write("Name: ");
                contact.Name = Console.ReadLine()!;

                Console.Write("Phone: ");
                contact.Phone = Console.ReadLine()!;

                Console.Write("Email: ");
                contact.Email = Console.ReadLine()!;

                service.AddContact(contact);

                service.SaveToFile();

                Console.WriteLine("Contact Added successfully!");

            }

            else if (choice == 2)
            {
                foreach (var contact in service.GetAllContacts())
                {
                    Console.WriteLine($"{contact.Id} - {contact.Name} - {contact.Phone} - {contact.Email}");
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
                int id;

                while (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.Write("Invalid input! Enter valid Id: ");
                }

                var contact = service.ViewContactById(id);

                if (contact != null)
                {
                    Console.WriteLine
                    (
                        $"{contact.Id} - {contact.Name} - {contact.Phone} - {contact.Email}"
                    );
                }
                else
                {
                    Console.WriteLine("Contact not found!");
                }
            }

            else if (choice == 6)
            {
                Console.Write("Enter Id to update: ");

                int id;

                while (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.Write("Invalid input! Enter valid Id: ");
                }
                service.UpdateById(id);
            }

            else if (choice == 7)
            {
                Console.Write("Enter Id to delete: ");

                int id;

                while (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.Write("Invalid input! Enter valid Id: ");
                }

                service.DeleteById(id);
            }


            else if (choice == 8)
            {
                break;
            }

            else
            {
                Console.WriteLine("Invalid option!");
            }



        }
    }
}
//     public GetValidNumber(string message)
//     {
//         int number;

//         Console.Write(message);

//         while (!int.TryParse(Console.ReadLine(), out number))
//         {
//             Console.Write("Invalid input! Enter valid number: ");
//         }

//         return number;
//     }
// }
