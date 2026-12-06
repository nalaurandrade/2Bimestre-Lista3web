
CREATE TABLE dbo.Teachers
(
    Id INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Teachers PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL,
    Email NVARCHAR(320) NOT NULL
);

INSERT INTO Teachers (Name, Email)
VALUES ('H1', 'h1@gmail.com.br');

INSERT INTO Teachers (Name, Email)
VALUES ('H2', 'h2@gmail.com.br');

SELECT * FROM Teachers;