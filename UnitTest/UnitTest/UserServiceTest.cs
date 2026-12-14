using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LogicLayer.Domain;
using LogicLayer.Request;
using LogicLayer.Service;
using TestingLayer.FakeRepositorys;
using Xunit;

namespace TestingLayer.UnitTest
{
    public class UserServiceTest
    {
        private readonly FakeUserRepository _userRepository = new FakeUserRepository();
        private readonly UserService _service;

        public UserServiceTest()
        {
            _service = new UserService(_userRepository);
        }

        [Fact]
        public void CreateUser_ValidRequest_AddsOneUserToRepository()
        {
            CreateUserRequest request = new CreateUserRequest(name: "Jan", password: "Wachtwoord123", email: "jan@voorbeeld.nl");

            _service.CreateUser(request);

            Assert.Single(_userRepository.AddedUsers);
        }

        [Theory]
        [InlineData("Jan", "Wachtwoord123", "jan@voorbeeld.nl")]
        [InlineData("Fatima", "Sterk!Wachtwoord9", "fatima@voorbeeld.nl")]
        public void CreateUser_ValidRequest_PassesNameAndEmailToUser(string name, string password, string email)
        {
            CreateUserRequest request = new CreateUserRequest(name: name, password: password, email: email);

            _service.CreateUser(request);

            User user = _userRepository.AddedUsers[0];
            Assert.Equal(name, user.Name);
            Assert.Equal(email, user.Email);
        }

        [Theory]
        [InlineData("Wachtwoord123")]
        [InlineData("Sterk!Wachtwoord9")]
        public void CreateUser_ValidRequest_StoresHashThatMatchesPassword(string password)
        {
            CreateUserRequest request = new CreateUserRequest(name: "Jan", password: password, email: "jan@voorbeeld.nl");

            _service.CreateUser(request);

            User user = _userRepository.AddedUsers[0];
            Assert.NotEqual(password, user.Password);
            Assert.True(BCrypt.Net.BCrypt.Verify(password, user.Password));
        }     
    }
}
