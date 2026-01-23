using Newtonsoft.Json;
using ShoppingApplication.Model;
using ShoppingApplication.ViewModel;

namespace ShoppingApplication.Services
{
    /// <summary>
    /// Provides utility to load contents to and from JSON
    /// </summary>
    internal class UserService
    {
        /// <summary>
        /// Load user data from a JSON file and store it in the Users list.
        /// </summary>
        /// <param name="filePath">Path of the JSON file</param>
        public void LoadUsersFromJson(string filePath)
        {
            try
            {
                string jsonData = File.ReadAllText(filePath);
                List<User> users = JsonConvert.DeserializeObject<List<User>>(jsonData) !;

                if (users != null)
                {
                    UserAccountHandler.Users = users;
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine($"{exception.Message}");
            }
        }

        /// <summary>
        /// Save current Users list back to JSON file.
        /// </summary>
        public void SaveUsersToJson()
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(UserAccountHandler.Users, Formatting.Indented);
                File.WriteAllText("UserDetails.json", jsonData);
            }
            catch (Exception exception)
            {
                Console.WriteLine($"{exception.Message}");
            }
        }
    }
}