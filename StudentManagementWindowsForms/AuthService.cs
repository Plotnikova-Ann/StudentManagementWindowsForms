using System.Collections.Generic;

namespace StudentManagementWindowsForms
{
    public class AuthService
    {
        private List<User> users = new List<User>
        {
            new User { Username = "admin", Password = "admin123", Role = UserRole.Admin },
            new User { Username = "teacher", Password = "teacher123", Role = UserRole.Teacher }
        };

        public User CurrentUser { get; private set; }

        public bool Login(string username, string password)
        {
            var user = users.Find(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public bool IsAuthenticated() => CurrentUser != null;
    }
}