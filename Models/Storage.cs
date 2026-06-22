namespace AuthenticationAndAuthorization.Models
{
    public class Storage
    {
        public class User
        {
            public int Id { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
        }

        public class Note
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public string Text { get; set; }
        }

        public static class InMemoryDb
        {
            public static List<User> Users { get; set; } = new List<User>
        {
            new User { Id = 1, Username = "admin", Password = "123" }
        };

            public static List<Note> Notes { get; set; } = new List<Note>();
        }
    }
}
