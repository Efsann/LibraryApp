using System.Data;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public sealed class AuthorRepository : SqlRepository<Author>
    {
        protected override string TableName => "dbo.Authors";
        protected override string Columns => "Id, FullName";
        protected override string InsertSql =>
            "INSERT INTO dbo.Authors (FullName) OUTPUT INSERTED.Id VALUES (@FullName)";
        protected override string UpdateSql =>
            "UPDATE dbo.Authors SET FullName = @FullName WHERE Id = @Id";

        protected override Author ReadEntity(SqlDataReader reader)
        {
            return new Author
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1)
            };
        }

        protected override void AddParameters(SqlCommand command, Author entity)
        {
            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = entity.FullName;
        }

        protected override int GetId(Author entity) => entity.Id;
    }
}
