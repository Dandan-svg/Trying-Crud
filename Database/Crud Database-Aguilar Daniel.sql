USE BankDB;


CREATE TABLE Customers
(
    Id INT auto_increment primary KEY,
    FullName NVARCHAR(100),
    Address NVARCHAR(200),
    Contact NVARCHAR(50)
);