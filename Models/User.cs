using StorageSysten.Models.Dtos;

namespace StorageSysten.Models
{
    public class User
    {
        public User() { }


        public User(string name, string email, string password)
        {
            Name = name;
            Email = email;
            Password = password;
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public static implicit operator UserDto(User user) {
            return new UserDto(user.Name, user.Email, user.Password);
        }
    }
    
}
