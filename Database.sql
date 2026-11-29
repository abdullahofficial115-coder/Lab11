IF DB_ID(N'Lab10') IS NULL
    CREATE DATABASE Lab10;
GO
USE Lab10;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.usertable', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.usertable (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        username VARCHAR(50) NULL,
        userpass VARCHAR(50) NULL
    );
    INSERT INTO dbo.usertable (username, userpass)
    VALUES ('student', 'Lab10Demo1'), ('reader', 'Lab10Demo2');
END;

IF OBJECT_ID(N'dbo.book', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.book (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        title VARCHAR(50) NULL,
        description VARCHAR(50) NULL,
        price INT NULL,
        bookquantity INT NULL,
        cata INT NULL,
        image VARCHAR(MAX) NULL
    );
    INSERT INTO dbo.book (title, description, price, bookquantity, cata, image)
    VALUES
        ('The Psychology of Money', 'Timeless lessons on wealth, greed, and happiness', 100, 20, 1, 'cover1.png'),
        ('A Beginner Guide To The Stock Market', 'Everything You Need To Start Making Money Today', 100, 20, 1, 'cover2.png'),
        ('book6', 'Science reference book', 100, 12, 1, 'cover1.png'),
        ('C# Programming', 'Getting started with C#', 80, 15, 2, 'b2.png'),
        ('Basic Mathematics', 'Foundations of mathematics', 65, 15, 3, 'b3.png'),
        ('Introduction to IT', 'Information technology essentials', 70, 15, 4, 'b4.png'),
        ('General Knowledge', 'Selected readings', 55, 15, 5, 'b5.png'),
        ('Data Fundamentals', 'An introduction to working with data', 90, 15, 6, 'b6.png');
END;

IF OBJECT_ID(N'dbo.bookorder', N'U') IS NULL
    CREATE TABLE dbo.bookorder (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        custname VARCHAR(50) NOT NULL,
        orderdate DATE NOT NULL DEFAULT (GETDATE()),
        total INT NULL
    );

IF OBJECT_ID(N'dbo.orderline', N'U') IS NULL
    CREATE TABLE dbo.orderline (
        id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        itemname VARCHAR(50) NOT NULL,
        itemquant INT NOT NULL,
        itemprice INT NOT NULL,
        orderid INT NOT NULL
    );
COMMIT TRANSACTION;
