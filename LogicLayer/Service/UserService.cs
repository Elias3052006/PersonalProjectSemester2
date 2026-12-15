using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayer.Domain;
using LogicLayer.Interfaces;
using LogicLayer.Request;

namespace LogicLayer.Service
{
    public class UserService
    {

        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void CreateUser(CreateUserRequest request)
        {
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            User user = new User(request.Name, request.Email, passwordHash);
            _userRepository.Add(user);
        }
        public User? Login(string Email, string password)
        {
            User? user = _userRepository.GetByEmail(Email);
            if (user == null) 
            {
                return null;
            }
            bool passwordIsCorrect = BCrypt.Net.BCrypt.Verify(password, user.Password);

            if (!passwordIsCorrect)
            {
                return null;
            }
            else
            {
                return user;
            }
        }
    }
}
