using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayer.Domain;
using LogicLayer.Interfaces;

namespace TestingLayer.FakeRepositorys
{
    public class FakeUserRepository : IUserRepository
    {
        public List<User> AddedUsers { get; } = new List<User>();

        public void Add(User user)
        {
            AddedUsers.Add(user);
        }

        public User? GetByEmail(string email)
        {
            return AddedUsers.FirstOrDefault(u => u.Email == email);
        }
    }
}
