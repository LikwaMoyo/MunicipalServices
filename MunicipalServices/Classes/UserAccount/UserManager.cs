namespace MunicipalServices.Classes
{
    /// <summary>
    /// Handles user registration, login, and persistent storage for Municipal Services users.
    /// </summary>
    public class UserManager
    {
        /// <summary>
        /// Stores the list of registered users in memory.
        /// </summary>
        private Dictionary<string, UserClass> usersList = new Dictionary<string, UserClass>();

        /// <summary>
        /// File path for storing registered users.
        /// </summary>
        private readonly string filePath = "users.txt";

        //---------------------------------------------------------------------//
        /// <summary>
        /// Default constructor. Loads users from file on initialization.
        /// </summary>
        public UserManager()
        {
            LoadUsersFromFile();
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <param name="username">Login username.</param>
        /// <param name="password">Plain-text password.</param>
        /// <param name="firstName">First name of the user.</param>
        /// <param name="surname">Surname of the user.</param>
        /// <param name="phoneNumber">Contact number.</param>
        /// <returns>True if registration succeeded, false if username exists.</returns>
        public bool RegisterUser(string username, string password, string firstName, string surname, string phoneNumber)
        {
            if (usersList.ContainsKey(username))
            {
                Console.WriteLine("Username already exists.");
                return false;
            }

            string salt = PasswordHasher.GenerateSalt();
            string passwordHash = PasswordHasher.HashPassword(password, salt);

            UserClass newUser = new UserClass(username, passwordHash, salt, firstName, surname, phoneNumber);
            usersList[username] = newUser;

            SaveUsersToFile();
            Console.WriteLine("User registered successfully.");
            return true;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Logs in an existing user.
        /// </summary>
        /// <param name="username">Login username.</param>
        /// <param name="password">Plain-text password.</param>
        /// <returns>True if login successful; otherwise, false.</returns>
        public bool LoginUser(string username, string password)
        {
            if (usersList.TryGetValue(username, out UserClass user))
            {
                if (PasswordHasher.VerifyPassword(password, user.PasswordHash, user.Salt))
                {
                    Console.WriteLine("Login successful.");
                    return true;
                }
            }

            Console.WriteLine("Invalid username or password.");
            return false;
        }


        //---------------------------------------------------------------------//
        /// <summary>
        /// Saves all users to file.
        /// </summary>
        private void SaveUsersToFile()
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var user in usersList.Values)
                {
                    writer.WriteLine($"{user.Username}|{user.PasswordHash}|{user.Salt}|{user.FirstName}|{user.Surname}|{user.PhoneNumber}");
                }
            }
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Loads users from file into memory.
        /// </summary>
        private void LoadUsersFromFile()
        {
            if (!File.Exists(filePath)) return;

            foreach (string line in File.ReadAllLines(filePath))
            {
                var parts = line.Split('|'); 
                if (parts.Length == 6)
                {
                    string username = parts[0];
                    string passwordHash = parts[1];
                    string salt = parts[2];
                    string firstName = parts[3];
                    string surname = parts[4];
                    string phoneNumber = parts[5];

                    usersList[username] = new UserClass(username, passwordHash, salt, firstName, surname, phoneNumber);
                }
            }
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to validate user login credentials.
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public UserClass? ValidateLogin(string username, string password)
        {
            if (usersList.TryGetValue(username, out UserClass user))
            {
                if (PasswordHasher.VerifyPassword(password, user.PasswordHash, user.Salt))
                    return user;
            }
            return null;
        }
    }
}
//---------------------------------------------[...]---------------------------------------------//