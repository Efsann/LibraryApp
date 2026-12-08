using System.Data;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public sealed class BookRepository : SqlRepository<Book>
    {
        protected override string TableName => "dbo.Books";
        protected override string Columns => "Id, Title, AuthorId";
        protected override string InsertSql =>
            "INSERT INTO dbo.Books (Title, AuthorId) OUTPUT INSERTED.Id VALUES (@Title, @AuthorId)";
        protected override string UpdateSql =>
            "UPDATE dbo.Books SET Title = @Title, AuthorId = @AuthorId WHERE Id = @Id";

        protected override Book ReadEntity(SqlDataReader reader)
        {
            return new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                AuthorId = reader.GetInt32(2)
            };
        }

        protected override void AddParameters(SqlCommand command, Book entity)
        {
            command.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = entity.Title;
            command.Parameters.Add("@AuthorId", SqlDbType.Int).Value = entity.AuthorId;
        }

        protected override int GetId(Book entity) => entity.Id;
    }
}
