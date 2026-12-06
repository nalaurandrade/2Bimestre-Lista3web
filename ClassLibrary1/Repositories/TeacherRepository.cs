using System.Data;
using Microsoft.Data.SqlClient;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly string _connectionString;

        public TeacherRepository(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            _connectionString = connectionString;
        }
        public void AddTeacher(Teacher teacher)
        {
            ArgumentNullException.ThrowIfNull(teacher);
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("INSERT INTO dbo.Teachers ([Name], Email) OUTPUT INSERTED.Id VALUES (@Name, @Email);", connection);
            AddTeacherParameters(command, teacher);
            connection.Open();
            teacher.Id = (int)command.ExecuteScalar()!;
        }

        public void DeleteTeacher(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("DELETE FROM dbo.Teachers WHERE Id = @Id;", connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<Teacher> GetAllTeachers()
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("SELECT Id, [Name], Email FROM dbo.Teachers ORDER BY Id;", connection);
            connection.Open();
            using var reader = command.ExecuteReader();
            var teachers = new List<Teacher>();
            while (reader.Read())
            {
                teachers.Add(MapTeacher(reader));
            }
            return teachers;
        }

        public Teacher GetTeacherById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("SELECT Id, [Name], Email FROM dbo.Teachers WHERE Id = @Id;", connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            connection.Open();
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapTeacher(reader) : null;
        }
        public void UpdateTeacher(Teacher teacher)
        {
            ArgumentNullException.ThrowIfNull(teacher);
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("UPDATE dbo.Teachers SET [Name] = @Name, Email = @Email WHERE Id = @Id;", connection);
            AddTeacherParameters(command, teacher);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = teacher.Id;
            connection.Open();
            command.ExecuteNonQuery();
        }

        private static void AddTeacherParameters(SqlCommand command, Teacher teacher)
        {
            ArgumentNullException.ThrowIfNull(teacher.Name);
            ArgumentNullException.ThrowIfNull(teacher.Email);
            if (teacher.Name.Length > 200 || teacher.Email.Length > 320)
            {
                throw new ArgumentException("Name deve ter at� 200 caracteres e Email at� 320.", nameof(teacher));
            }
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = teacher.Name;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 320).Value = teacher.Email;
        }
        private static Teacher MapTeacher(SqlDataReader reader) => new Teacher
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Email = reader.GetString(2)
        };
    }
}
