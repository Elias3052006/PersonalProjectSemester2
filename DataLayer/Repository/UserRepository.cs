using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.DataContext;
using LogicLayer.Domain;
using LogicLayer.Interfaces;
using MySqlConnector;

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
    }
}
