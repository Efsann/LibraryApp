using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public abstract class SqlRepository<T> : IBaseRepository<T> where T : class
    {
        protected abstract string TableName { get; }
        protected abstract string Columns { get; }
        protected abstract string InsertSql { get; }
        protected abstract string UpdateSql { get; }

        public List<T> GetAll()
        {
            var entities = new List<T>();

            using (var connection = CreateConnection())
            using (var command = new SqlCommand($"SELECT {Columns} FROM {TableName}", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        entities.Add(ReadEntity(reader));
                    }
                }
            }

            return entities;
        }

        public T GetById(int id)
        {
            using (var connection = CreateConnection())
            using (var command = new SqlCommand($"SELECT {Columns} FROM {TableName} WHERE Id = @Id", connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? ReadEntity(reader) : null;
                }
            }
        }

        public int Add(T entity)
        {
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(InsertSql, connection))
            {
                AddParameters(command, entity);
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        public void Update(T entity)
        {
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(UpdateSql, connection))
            {
                AddParameters(command, entity);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = GetId(entity);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = CreateConnection())
            using (var command = new SqlCommand($"DELETE FROM {TableName} WHERE Id = @Id", connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        protected abstract T ReadEntity(SqlDataReader reader);
        protected abstract void AddParameters(SqlCommand command, T entity);
        protected abstract int GetId(T entity);

        private static SqlConnection CreateConnection()
        {
            var settings = ConfigurationManager.ConnectionStrings["LibraryDB"];
            if (settings == null)
            {
                throw new ConfigurationErrorsException("LibraryDB connection string is missing from App.config.");
            }

            return new SqlConnection(settings.ConnectionString);
        }
    }
}
