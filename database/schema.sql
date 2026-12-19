-- Empty tables and stored procedures used by the shop. No customer or product data is included.
CREATE TABLE [account_lock] (
    [Id] INT NOT NULL PRIMARY KEY,
    [email] NVARCHAR(50),
    [lockdate] DATETIME,
    [unlockdate] DATETIME
);
GO

CREATE TABLE [ADMIN] (
    [AdminID] INT NOT NULL PRIMARY KEY,
    [Email] NVARCHAR(50),
    [Password] NVARCHAR(50),
    [Role] NVARCHAR(50)
);
GO

CREATE TABLE [ALL_Products] (
    [ID] INT NOT NULL,
    [Title] VARCHAR(50) NOT NULL PRIMARY KEY,
    [Description] VARCHAR(MAX),
    [Price] NVARCHAR(50),
    [Image] VARCHAR(50),
    [Author] VARCHAR(50),
    [Genre] VARCHAR(50)
);
GO

CREATE TABLE [Background_Image] (
    [Id] INT NOT NULL PRIMARY KEY,
    [images] NVARCHAR(20)
);
GO

CREATE TABLE [BS_LOL] (
    [BS_ID] INT NOT NULL PRIMARY KEY,
    [BS_Image] NVARCHAR(50),
    [BS_Title] NVARCHAR(50),
    [BS_Author] NVARCHAR(50)
);
GO

CREATE TABLE [BS_mlbb] (
    [BS_ID] INT NOT NULL PRIMARY KEY,
    [BS_Image] NVARCHAR(50),
    [BS_Title] NVARCHAR(50),
    [BS_Author] NVARCHAR(50)
);
GO

CREATE TABLE [BS_skins] (
    [BS_ID] INT NOT NULL PRIMARY KEY,
    [BS_Image] NVARCHAR(50),
    [BS_Title] NVARCHAR(50),
    [BS_Author] NVARCHAR(50)
);
GO

CREATE TABLE [BS_var1] (
    [BS_ID] INT NOT NULL PRIMARY KEY,
    [BS_Image] NVARCHAR(50),
    [BS_Title] NVARCHAR(50),
    [BS_Author] NVARCHAR(50)
);
GO

CREATE TABLE [BS_var2] (
    [BS_ID] INT NOT NULL PRIMARY KEY,
    [BS_Image] NVARCHAR(50),
    [BS_Title] NVARCHAR(50),
    [BS_Author] NVARCHAR(50)
);
GO

CREATE TABLE [changerequest] (
    [Id] NVARCHAR(50) NOT NULL PRIMARY KEY,
    [email] NVARCHAR(50) NOT NULL,
    [datetime] DATETIME NOT NULL,
    [used] NVARCHAR(1) NOT NULL
);
GO

CREATE TABLE [counter] (
    [Id] INT NOT NULL PRIMARY KEY,
    [count] NCHAR(10)
);
GO

CREATE TABLE [eventlogging] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [event] NVARCHAR(50),
    [email] NVARCHAR(50),
    [datetime] DATETIME
);
GO

CREATE TABLE [ORDERS] (
    [OrderID] VARCHAR(50) NOT NULL PRIMARY KEY,
    [FirstName] VARCHAR(50) NOT NULL,
    [LastName] VARCHAR(50) NOT NULL,
    [Address] VARCHAR(MAX) NOT NULL,
    [ZipCode] VARCHAR(50) NOT NULL,
    [PhoneNo] VARCHAR(50) NOT NULL,
    [totalamount] NVARCHAR(50) NOT NULL,
    [datetime] DATETIME NOT NULL
);
GO

CREATE TABLE [OTP] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [code] NVARCHAR(50)
);
GO

CREATE TABLE [RATINGS] (
    [RatingID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [rating] INT,
    [review] VARCHAR(MAX),
    [Title] VARCHAR(50) REFERENCES ALL_Products(Title),
    [datetime] DATETIME
);
GO

CREATE TABLE [REGISTRATION] (
    [Id] NVARCHAR(50) NOT NULL PRIMARY KEY,
    [First_Name] NVARCHAR(50),
    [Last_Name] NVARCHAR(50),
    [Email] NVARCHAR(MAX),
    [Password] NVARCHAR(MAX),
    [account_status] NVARCHAR(10),
    [Verified] NVARCHAR(10)
);
GO

CREATE TABLE [user_attempts] (
    [email] NVARCHAR(50) NOT NULL PRIMARY KEY,
    [attempts] INT,
    [resetattempts] INT,
    [lockdate] DATETIME,
    [unlockdate] DATETIME,
    [status] NVARCHAR(10)
);
GO

CREATE PROCEDURE [dbo].[Adventure_CRUD]
    @Action VARCHAR(10),
    @BookId INT = NULL,
    @Title  VARCHAR(100) = NULL,
    @Author VARCHAR(100) = NULL,
    @Image  VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Action = 'SELECT' SELECT * FROM BS_skins;
    IF @Action = 'INSERT' INSERT INTO BS_skins (BS_ID, BS_Image, BS_Title, BS_Author) VALUES (@BookId, @Image, @Title, @Author);
    IF @Action = 'UPDATE' UPDATE BS_skins SET BS_Image = @Image, BS_Title = @Title, BS_Author = @Author WHERE BS_ID = @BookId;
    IF @Action = 'DELETE' DELETE FROM BS_skins WHERE BS_ID = @BookId;
END
GO

CREATE PROCEDURE [dbo].[Action_CRUD]
    @Action VARCHAR(10),
    @BookId INT = NULL,
    @Title  VARCHAR(100) = NULL,
    @Author VARCHAR(100) = NULL,
    @Image  VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Action = 'SELECT' SELECT * FROM BS_var1;
    IF @Action = 'INSERT' INSERT INTO BS_var1 (BS_ID, BS_Image, BS_Title, BS_Author) VALUES (@BookId, @Image, @Title, @Author);
    IF @Action = 'UPDATE' UPDATE BS_var1 SET BS_Image = @Image, BS_Title = @Title, BS_Author = @Author WHERE BS_ID = @BookId;
    IF @Action = 'DELETE' DELETE FROM BS_var1 WHERE BS_ID = @BookId;
END
GO

CREATE PROCEDURE [dbo].[Thriller_CRUD]
    @Action VARCHAR(10),
    @BookId INT = NULL,
    @Title  VARCHAR(100) = NULL,
    @Author VARCHAR(100) = NULL,
    @Image  VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Action = 'SELECT' SELECT * FROM BS_var2;
    IF @Action = 'INSERT' INSERT INTO BS_var2 (BS_ID, BS_Image, BS_Title, BS_Author) VALUES (@BookId, @Image, @Title, @Author);
    IF @Action = 'UPDATE' UPDATE BS_var2 SET BS_Image = @Image, BS_Title = @Title, BS_Author = @Author WHERE BS_ID = @BookId;
    IF @Action = 'DELETE' DELETE FROM BS_var2 WHERE BS_ID = @BookId;
END
GO
