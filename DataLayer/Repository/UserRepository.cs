using DataLayer.DataContext;
using LogicLayer.Domain;
using LogicLayer.Interfaces;
using MySqlConnector;
using System;


namespace DataLayer.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DatabaseContext _context;

        public UserRepository(DatabaseContext context)
        {
            _context = context;
        }

        public void Add(User user)
        {
            ArgumentNullException.ThrowIfNull(user);

            using var connection = _context.CreateConnection();
            connection.Open();

            const string insertUser = @"
                INSERT INTO `user` (Name, Email, PasswordHash)
                VALUES (@Name, @Email, @PasswordHash);";

            using var command = new MySqlCommand(insertUser, connection);
            command.Parameters.AddWithValue("@Name", user.Name);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@PasswordHash", user.Password);

            try
            {
                command.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                throw new ArgumentException("This email address is already in use");
            }
        }

        public User? GetByEmail(string email)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);

            using var connection = _context.CreateConnection();
            connection.Open();

            const string selectUser = @"
                SELECT UserId, Name, Email, PasswordHash
                FROM `user`
                WHERE Email = @Email
                LIMIT 1;";

            using var command = new MySqlCommand(selectUser, connection);
            command.Parameters.AddWithValue("@Email", email);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return new User(
                reader.GetInt32("UserId"),
                reader.GetString("Name"),
                reader.GetString("Email"),
                reader.GetString("PasswordHash"));
        }

        public User GetById(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            const string selectUser = @"
                SELECT UserId, Name, Email, PasswordHash
                FROM `user`
                WHERE UserId = @UserId
                LIMIT 1;";

            using var command = new MySqlCommand(selectUser, connection);
            command.Parameters.AddWithValue("@UserId", id);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
            {
                throw new KeyNotFoundException("Gebruiker met Id " + id + " bestaat niet");
            }

            return new User(
                reader.GetInt32("UserId"),
                reader.GetString("Name"),
                reader.GetString("Email"),
                reader.GetString("PasswordHash"));
        }
    }
}