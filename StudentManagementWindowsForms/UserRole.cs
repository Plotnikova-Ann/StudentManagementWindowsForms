namespace StudentManagementWindowsForms
{
    public enum UserRole
    {
        Admin,
        Teacher
    }

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }
        public string DisplayRole => Role == UserRole.Admin ? "Администратор" : "Преподаватель";
    }
}