// <copyright file="Operations.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ContactManager.Controller
{
    using System.Xml.Linq;
    using global::ContactManager.Model;

    /// <summary>
    /// Provides functionality to edit specific contact details.
    /// </summary>
    public static class Operations
    {
        /// <summary>
        /// Edits the contact details of a user.
        /// </summary>
        public static void EditContact()
        {
            if (ContactDetails.Names.Count != 0)
            {
                Console.WriteLine("Enter the contact Detail :");
                int index = Operations.Search();
                Console.WriteLine("[1]-To edit the contact name");
                Console.WriteLine("[2]-To edit the contact number");
                Console.WriteLine("[3]-To edit the contact email ID");
                string? option = Console.ReadLine()?.ToUpper();
                switch (option)
                {
                    case "1":
                        Operations.EditName(index);
                        break;
                    case "2":
                        Operations.EditNumber(index);
                        break;
                    case "3":
                        Operations.EditEmail(index);
                        break;
                    default:
                        Console.WriteLine("Invalid Option.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Your contact list is empty.");
            }
        }

        /// <summary>
        /// Edits the name of a user at the specified index.
        /// </summary>
        /// <param name="indexToEdit">The new name to assign to the user.</param>
        public static void EditName(int indexToEdit)
        {
            Console.WriteLine("enter new name");
            string? newName = Console.ReadLine() !.ToUpper();
            string uneditedSortedName = ContactDetails.Names[indexToEdit];
            int indexOfUnsorted = ContactDetails.SortedNames.IndexOf(uneditedSortedName);
            ContactDetails.Names[indexToEdit] = newName;
            ContactDetails.SortedNames[indexOfUnsorted] = newName;
        }

        /// <summary>
        /// Edits the number of a user at the specified index.
        /// </summary>
        /// <param name="indexToEdit">The position of the user in the list.</param>
        public static void EditNumber(int indexToEdit)
        {
            bool numberEdited = false;
            while (numberEdited != true)
            {
                Console.WriteLine("Enter the Number  : ");
                string? newNumber = Console.ReadLine() !;
                if (CheckValidity.IsNumberNotTaken(newNumber) == true && CheckValidity.IsValidNumber(newNumber) == true)
                {
                    ContactDetails.Numbers[indexToEdit] = newNumber;
                    numberEdited = true;
                }
                else if (CheckValidity.IsValidNumber(newNumber) == false)
                {
                    Console.WriteLine("Invalid number");
                }
                else
                {
                    Console.WriteLine("The number you have entered already exists in your contact list.");
                }
            }
        }

        /// <summary>
        /// Edits the email address of a user at the specified index.
        /// </summary>
        /// <param name="index">The position of the user in the list.</param>
        public static void EditEmail(int index)
        {
            bool emailEdited = false;
            while (emailEdited != true)
            {
                Console.WriteLine("Enter Email  : ");
                string? newEmail = Console.ReadLine() !;
                if (CheckValidity.IsEmailNotTaken(newEmail) == true && CheckValidity.IsValidEmail(newEmail) == true)
                {
                    ContactDetails.Emails[index] = newEmail;
                    emailEdited = true;
                }
                else if (CheckValidity.IsValidEmail(newEmail) == false)
                {
                    Console.WriteLine("Invalid mail ID");
                }
                else
                {
                    Console.WriteLine("The mail ID that you have entered already exists in your contact list.");
                }
            }
        }

        /// <summary>
        /// Displays the contact details of a specific user.
        /// </summary>
        public static void DisplayContactDetails()
        {
            Console.WriteLine("Select the specifc contact to be viewd");
            string? displayText = Console.ReadLine() !.ToUpper();
            if (ContactDetails.SortedNames.Contains(displayText))
            {
                    int index = ContactDetails.Names.IndexOf(displayText);
                    Console.WriteLine("Name   : " + ContactDetails.Names[index]);
                    Console.WriteLine("Number : " + ContactDetails.Numbers[index]);
                    Console.WriteLine("Email  : " + ContactDetails.Emails[index]);
            }
            else
            {
                Console.WriteLine("No contact named " + displayText + " is availabe in your contacts!");
            }
        }

        /// <summary>
        /// Searches for a contact based on specified criteria.
        /// </summary>
        /// <returns> returns the index.</returns>
        public static int Search()
        {
            int textFound = 0;
            int value = -1;
            if (ContactDetails.Names.Count != 0)
            {
                Console.WriteLine("Enter the contact details:");
                string? textToSearch = Console.ReadLine() !;
                string? textToSearchInUpper = textToSearch.ToUpper();
                if (ContactDetails.SortedNames.Contains(textToSearchInUpper))
                {
                    int index = ContactDetails.Names.IndexOf(textToSearchInUpper);
                    if (index != -1)
                    {
                        Console.WriteLine("Name   : " + ContactDetails.Names[index]);
                        Console.WriteLine("Number : " + ContactDetails.Numbers[index]);
                        Console.WriteLine("Email  : " + ContactDetails.Emails[index]);
                        textFound = 1;
                        value = index;
                    }
                }

                if (ContactDetails.Emails.Contains(textToSearch))
                {
                    int index = ContactDetails.Emails.IndexOf(textToSearch);
                    if (index != -1)
                    {
                        Console.WriteLine("Name   : " + ContactDetails.Names[index]);
                        Console.WriteLine("Number : " + ContactDetails.Numbers[index]);
                        Console.WriteLine("Email  : " + ContactDetails.Emails[index]);
                        textFound = 1;
                        value = index;
                    }
                }

                if (ContactDetails.Numbers.Contains(textToSearch))
                {
                    int index = ContactDetails.Numbers.IndexOf(textToSearch);
                    if (index != -1)
                    {
                        Console.WriteLine("Name   : " + ContactDetails.Names[index]);
                        Console.WriteLine("Number : " + ContactDetails.Numbers[index]);
                        Console.WriteLine("Email  : " + ContactDetails.Emails[index]);
                        textFound = 1;
                        value = index;
                    }
                }

                if (textFound == 0)
                {
                    Console.WriteLine("The text you have entered is not available");
                }
            }
            else
            {
                Console.WriteLine("Your Contact List is empty!");
            }

            return value;
        }
    }
}