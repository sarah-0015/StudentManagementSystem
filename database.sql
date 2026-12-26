create database studentdb;
use studentdb;
create table Students(
Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Course NVARCHAR(100) NOT NULL,
    Age INT NOT NULL
);

select * from Students;

