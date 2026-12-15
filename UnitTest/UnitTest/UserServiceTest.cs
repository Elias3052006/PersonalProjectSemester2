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

        private void Register(string name, string email, string password)
        {
            _service.CreateUser(new CreateUserRequest(name: name, password: password, email: email));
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



        [Fact]
        public void Login_CorrectCredentials_ReturnsUser()
        {
            Register("Jan", "jan@voorbeeld.nl", "Wachtwoord123");

            User? user = _service.Login("jan@voorbeeld.nl", "Wachtwoord123");

            Assert.NotNull(user);
            Assert.Equal("Jan", user.Name);
            Assert.Equal("jan@voorbeeld.nl", user.Email);
        }

        [Theory]
        [InlineData("Wachtwoord12")]
        [InlineData("wachtwoord123")]
        [InlineData("WACHTWOORD123")]
        [InlineData("Wachtwoord123 ")]
        [InlineData("")]
        public void Login_WrongPassword_ReturnsNull(string wrongPassword)
        {
            Register("Jan", "jan@voorbeeld.nl", "Wachtwoord123");

            User? user = _service.Login("jan@voorbeeld.nl", wrongPassword);

            Assert.Null(user);
        }

        [Fact]
        public void Login_UnknownEmail_ReturnsNull()
        {
            Register("Jan", "jan@voorbeeld.nl", "Wachtwoord123");

            User? user = _service.Login("onbekend@voorbeeld.nl", "Wachtwoord123");

            Assert.Null(user);
        }

        [Fact]
        public void Login_NoUsersRegistered_ReturnsNull()
        {
            User? user = _service.Login("jan@voorbeeld.nl", "Wachtwoord123");

            Assert.Null(user);
        }

        [Fact]
        public void Login_TwoUsers_ReturnsTheUserBelongingToTheEmail()
        {
            Register("Jan", "jan@voorbeeld.nl", "Wachtwoord123");
            Register("Fatima", "fatima@voorbeeld.nl", "Sterk!Wachtwoord9");

            User? user = _service.Login("fatima@voorbeeld.nl", "Sterk!Wachtwoord9");

            Assert.NotNull(user);
            Assert.Equal("Fatima", user.Name);
        }

        [Fact]
        public void Login_PasswordOfAnotherUser_ReturnsNull()
        {
            Register("Jan", "jan@voorbeeld.nl", "Wachtwoord123");
            Register("Fatima", "fatima@voorbeeld.nl", "Sterk!Wachtwoord9");

            User? user = _service.Login("jan@voorbeeld.nl", "Sterk!Wachtwoord9");

            Assert.Null(user);
        }
    }
}