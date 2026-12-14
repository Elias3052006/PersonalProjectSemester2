using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Request
{
    public class CreateUserRequest
    {
        public string Name { get; }
        public string Password { get; }
        public string Email { get; }

        public CreateUserRequest(string name, string password, string email)
        {
            Name = name;
            Password = password;
            Email = email;
        }
    }
}
