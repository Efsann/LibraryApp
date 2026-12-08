using System.Data;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public sealed class MemberRepository : SqlRepository<Member>
    {
        protected override string TableName => "dbo.Members";
        protected override string Columns => "Id, FullName, Email";
        protected override string InsertSql =>
            "INSERT INTO dbo.Members (FullName, Email) OUTPUT INSERTED.Id VALUES (@FullName, @Email)";
        protected override string UpdateSql =>
            "UPDATE dbo.Members SET FullName = @FullName, Email = @Email WHERE Id = @Id";

        protected override Member ReadEntity(SqlDataReader reader)
        {
            return new Member
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Email = reader.GetString(2)
            };
        }

        protected override void AddParameters(SqlCommand command, Member entity)
        {
            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = entity.FullName;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = entity.Email;
        }

        protected override int GetId(Member entity) => entity.Id;
    }
}
