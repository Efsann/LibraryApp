IF DB_ID(N'LibraryDB') IS NULL
    CREATE DATABASE LibraryDB;
GO

USE LibraryDB;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.Authors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Authors
    (
        Id INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Authors PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL
    );
END;

IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        Id INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Books PRIMARY KEY,
        AuthorId INT NOT NULL,
        Title NVARCHAR(200) NOT NULL,
        CONSTRAINT FK_Books_Authors FOREIGN KEY (AuthorId) REFERENCES dbo.Authors (Id)
    );
END;

IF OBJECT_ID(N'dbo.Members', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Members
    (
        Id INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Members PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Email NVARCHAR(254) NOT NULL,
        CONSTRAINT UQ_Members_Email UNIQUE (Email)
    );
END;

IF OBJECT_ID(N'dbo.Loans', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Loans
    (
        Id INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Loans PRIMARY KEY,
        BookId INT NOT NULL,
        MemberId INT NOT NULL,
        LoanDate DATETIME2(0) NOT NULL,
        ReturnDate DATETIME2(0) NULL,
        CONSTRAINT FK_Loans_Books FOREIGN KEY (BookId) REFERENCES dbo.Books (Id),
        CONSTRAINT FK_Loans_Members FOREIGN KEY (MemberId) REFERENCES dbo.Members (Id)
    );
END;

COMMIT TRANSACTION;
