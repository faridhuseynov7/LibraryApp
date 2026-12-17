IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'LibraryDB')
BEGIN
    CREATE DATABASE LibraryDB;
END
GO

USE LibraryDB;
GO

-- 1. Authors cədvəli
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Authors')
BEGIN
    CREATE TABLE Authors (
        AuthorId INT IDENTITY(1,1) NOT NULL,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        Country NVARCHAR(50) NULL,
        CONSTRAINT PK_Authors PRIMARY KEY (AuthorId)
    );
END
GO

-- 2. Books cədvəli
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Books')
BEGIN
    CREATE TABLE Books (
        BookId INT IDENTITY(1,1) NOT NULL,
        Title NVARCHAR(150) NOT NULL,
        AuthorId INT NOT NULL,
        PublishYear INT NOT NULL,
        ISBN NVARCHAR(20) NULL,
        Stock INT NOT NULL DEFAULT 1,
        CONSTRAINT PK_Books PRIMARY KEY (BookId),
        CONSTRAINT FK_Books_Authors FOREIGN KEY (AuthorId)
            REFERENCES Authors(AuthorId) ON DELETE CASCADE
    );
END
GO

-- 3. Members cədvəli
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Members')
BEGIN
    CREATE TABLE Members (
        MemberId INT IDENTITY(1,1) NOT NULL,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(30) NULL,
        RegisterDate DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT PK_Members PRIMARY KEY (MemberId),
        CONSTRAINT UQ_Members_Email UNIQUE (Email)
    );
END
GO

-- 4. Loans cədvəli
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Loans')
BEGIN
    CREATE TABLE Loans (
        LoanId INT IDENTITY(1,1) NOT NULL,
        BookId INT NOT NULL,
        MemberId INT NOT NULL,
        LoanDate DATETIME NOT NULL DEFAULT GETDATE(),
        DueDate DATETIME NOT NULL,
        ReturnDate DATETIME NULL,
        CONSTRAINT PK_Loans PRIMARY KEY (LoanId),
        CONSTRAINT FK_Loans_Books FOREIGN KEY (BookId)
            REFERENCES Books(BookId),
        CONSTRAINT FK_Loans_Members FOREIGN KEY (MemberId)
            REFERENCES Members(MemberId)
    );
END
GO

-- Nümunə məlumatlar (Test üçün)
IF NOT EXISTS (SELECT 1 FROM Authors)
BEGIN
    INSERT INTO Authors (FirstName, LastName, Country) VALUES
    (N'Nizami', N'Gəncəvi', N'Azərbaycan'),
    (N'Cəlil', N'Məmmədquluzadə', N'Azərbaycan'),
    (N'George', N'Orwell', N'Böyük Britaniya');

    INSERT INTO Books (Title, AuthorId, PublishYear, ISBN, Stock) VALUES
    (N'Xəmsə', 1, 1188, '978-9952-001', 5),
    (N'Ölülər', 2, 1909, '978-9952-002', 4),
    (N'1984', 3, 1949, '978-0451-524', 6);

    INSERT INTO Members (FullName, Email, Phone) VALUES
    (N'Fərid Hüseynov', 'farid@mail.az', '+994501112233'),
    (N'Ofelya Əliyeva', 'ofelya@mail.az', '+994552223344');

    INSERT INTO Loans (BookId, MemberId, LoanDate, DueDate, ReturnDate) VALUES
    (1, 1, GETDATE(), DATEADD(DAY, 14, GETDATE()), NULL);
END
GO
