// <copyright file="CheckValidity.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ContactManager.Controller
{
    using System.Text.RegularExpressions;
    using global::ContactManager.Model;

    /// <summary>
    /// Provides methods to validate user input.
    /// </summary>
    public static class CheckValidity
    {
    /// <summary>
    /// Checks whether the specified user name already exists.
    /// </summary>
    /// <param name="userName">The user name to validate.</param>
    /// <returns><c>true</c> if the user name exists; otherwise, <c>false</c>.</returns>
        public static bool IsNameNotTaken(string userName)
        {
            bool nameExists = true;
            foreach (var name in ContactDetails.Names)
            {
                if (name == userName)
                {
                    nameExists = false;
                }
            }

            return nameExists;
        }

        /// <summary>
        /// Checks whether the specified number exists in the list.
        /// </summary>
        /// <param name="userNumber">The user’s number to validate.</param>
        /// <returns><c>true</c> if the number exists; otherwise, <c>false</c>.</returns>
        public static bool IsNumberNotTaken(string userNumber)
        {
            bool numberExists = true;
            foreach (var number in ContactDetails.Numbers)
            {
                if (number == userNumber)
                {
                    numberExists = false;
                }
            }

            return numberExists;
        }

        /// <summary>
        /// Checks whether the specified email address is valid.
        /// </summary>
        /// <param name="userEmail">The email address to validate.</param>
        /// <returns><c>true</c> if the email is valid; otherwise, <c>false</c>.</returns>
        public static bool IsEmailNotTaken(string userEmail)
        {
            bool nameExists = true;
            foreach (var email in ContactDetails.Emails)
            {
                if (email == userEmail)
                {
                    nameExists = false;
                }
            }

            return nameExists;
        }

        /// <summary>
        /// Checks whether the number is a valid one or no.
        /// </summary>
        /// <param name="userNumber"> number.</param>
        /// <returns> true or false.</returns>
        public static bool IsValidNumber(string userNumber)
        {
            return long.TryParse(userNumber, out _) && userNumber.Length == 10;
        }

        /// <summary>
        /// Checks whether the specified email address is valid.
        /// </summary>
        /// <param name="userEmail">The email address to validate.</param>
        /// <returns><c>true</c> if the email is valid; otherwise, <c>false</c>.</returns>
        public static bool IsValidEmail(string userEmail)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(userEmail, pattern, RegexOptions.IgnoreCase);
        }
    }
}