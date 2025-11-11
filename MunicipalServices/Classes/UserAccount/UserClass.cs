namespace MunicipalServices.Classes
{
    /// <summary>
    /// Represents a registered user of the Municipal Services System.
    /// Stores secure login credentials and basic contact information.
    /// </summary>
    public class UserClass
    {
        //---------------------------------------------------------------------//
        //                          USER IDENTITY DATA
        //---------------------------------------------------------------------//

        /// <summary>
        /// Gets or sets the username of the user.
        /// Used for login and authentication.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Gets or sets the first name of the user.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the surname (last name) of the user.
        /// </summary>
        public string Surname { get; set; }

        /// <summary>
        /// Gets or sets the contact phone number of the user.
        /// Used for notifications or municipal service updates.
        /// </summary>
        public string PhoneNumber { get; set; }

        //---------------------------------------------------------------------//
        //                         SECURITY CREDENTIALS
        //---------------------------------------------------------------------//

        /// <summary>
        /// Gets or sets the hashed password for authentication.
        /// </summary>
        public string PasswordHash { get; set; }

        /// <summary>
        /// Gets or sets the salt used for password hashing.
        /// </summary>
        public string Salt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the user account was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        //---------------------------------------------------------------------//
        //                          CONSTRUCTORS
        //---------------------------------------------------------------------//

        public UserClass() { }

        public UserClass(string username, string firstName, string surname, string phoneNumber)
        {
            Username = username;
            FirstName = firstName;
            Surname = surname;
            PhoneNumber = phoneNumber;
            CreatedAt = DateTime.Now;
        }

        public UserClass(string username, string passwordHash, string salt,
                         string firstName, string surname, string phoneNumber)
        {
            Username = username;
            PasswordHash = passwordHash;
            Salt = salt;
            FirstName = firstName;
            Surname = surname;
            PhoneNumber = phoneNumber;
            CreatedAt = DateTime.Now;
        }

        public UserClass(string username)
        {
            Username = username;
            CreatedAt = DateTime.Now;
        }

        ///---------------------------------------------------------------------//
        /// <summary>
        /// Returns the full name of the user in "FirstName Surname" format.
        /// </summary>
        public string GetFullName()
        {
            return $"{FirstName} {Surname}".Trim();
        }

        ///---------------------------------------------------------------------//
        /// <summary>
        /// Returns a short description of the user.
        /// </summary>
        public override string ToString()
        {
            return $"{GetFullName()} ({Username}) - {PhoneNumber}";
        }
    }
}
//---------------------------------------------[...]---------------------------------------------//