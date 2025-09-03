// <copyright file="Program.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ContactManager.View
{
    using ContactManager.Controller;

    /// <summary>
    /// Gets the main entry point of the program, which handles user choices.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Gets the main entry point of the Contact Manager app,  displays content on the main page.
        /// </summary>
        public static void Main()
        {
            bool exit = false;
            Console.WriteLine("Contact Manager!");
            while (exit != true)
            {
                Console.WriteLine("\n Enter your choice:");
                Console.WriteLine(" ");
                Console.WriteLine("     [1]-View your Contacts");
                Console.WriteLine("     [2]-Add new Contacts");
                Console.WriteLine("     [3]-Edit your Contacts");
                Console.WriteLine("     [4]-Delete your Contacts");
                Console.WriteLine("     [5]-Search a Contact");
                Console.WriteLine("     [6]-Exit the application");
                Console.WriteLine(" ");
                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Your Contacts:");
                        ContactManager.ViewContacts();
                        break;
                    case "2":
                        ContactManager.AddName();
                        ContactManager.AddNumber();
                        ContactManager.AddEmail();
                        break;
                    case "3":
                        Operations.EditContact();
                        break;
                    case "4":
                        ContactManager.DeleteContact();
                        break;
                    case "5":
                        Operations.Search();
                        break;
                    case "6":
                        Console.WriteLine("Thank you");
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid user choice!");
                        break;
                }
            }
        }
    }
}
