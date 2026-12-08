using System;
using System.Data;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public sealed class LoanRepository : SqlRepository<Loan>
    {
        protected override string TableName => "dbo.Loans";
        protected override string Columns => "Id, BookId, MemberId, LoanDate, ReturnDate";
        protected override string InsertSql =>
            "INSERT INTO dbo.Loans (BookId, MemberId, LoanDate, ReturnDate) " +
            "OUTPUT INSERTED.Id VALUES (@BookId, @MemberId, @LoanDate, @ReturnDate)";
        protected override string UpdateSql =>
            "UPDATE dbo.Loans SET BookId = @BookId, MemberId = @MemberId, " +
            "LoanDate = @LoanDate, ReturnDate = @ReturnDate WHERE Id = @Id";

        protected override Loan ReadEntity(SqlDataReader reader)
        {
            return new Loan
            {
                Id = reader.GetInt32(0),
                BookId = reader.GetInt32(1),
                MemberId = reader.GetInt32(2),
                LoanDate = reader.GetDateTime(3),
                ReturnDate = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4)
            };
        }

        protected override void AddParameters(SqlCommand command, Loan entity)
        {
            command.Parameters.Add("@BookId", SqlDbType.Int).Value = entity.BookId;
            command.Parameters.Add("@MemberId", SqlDbType.Int).Value = entity.MemberId;
            command.Parameters.Add("@LoanDate", SqlDbType.DateTime2).Value = entity.LoanDate;
            command.Parameters.Add("@ReturnDate", SqlDbType.DateTime2).Value = (object)entity.ReturnDate ?? DBNull.Value;
        }

        protected override int GetId(Loan entity) => entity.Id;
    }
}
