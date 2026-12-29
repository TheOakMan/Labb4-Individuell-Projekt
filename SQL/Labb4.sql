
 ----Avkommentera för att kunna köra om skriptet från början:
 --USE master;
 --GO

 DROP DATABASE IF EXISTS SchoolDB;
 GO

CREATE DATABASE SchoolDB COLLATE Finnish_Swedish_CI_AS;
GO

USE SchoolDB;
GO

-- Roles, departments and Grade Scores

CREATE TABLE StaffRole(
Id INT PRIMARY KEY IDENTITY(1,1),
Name NVARCHAR(50) NOT NULL
);

INSERT INTO StaffRole (Name)
VALUES
('Rektor'),          -- Id 1
('Lärare'),          -- Id 2 
('Administratör'),   -- Id 3
('Studievägledare'); -- Id 4

CREATE TABLE Department(
Id INT PRIMARY KEY IDENTITY(1,1),
Name NVARCHAR(50) NOT NULL
);

INSERT INTO Department (Name)
VALUES
('Ledning'),        -- Id 1
('Matte'),          -- Id 2
('NO'),             -- Id 3
('Språk'),          -- Id 4
('SO'),             -- Id 5
('Idrott'),         -- Id 6
('Administration'), -- Id 7
('Elevhälsa');      -- Id 8

CREATE TABLE GradeScore(
Id INT PRIMARY KEY IDENTITY(1,1),
Points DECIMAL(3,1) NOT NULL,
Letter CHAR(1) NOT NULL
);

INSERT INTO GradeScore (Points,Letter)
VALUES
(20, 'A'),    -- Id 1
(17.5, 'B'),  -- Id 2
(15, 'C'),    -- Id 3
(12.5, 'D'),  -- Id 4
(10, 'E'),    -- Id 5
(0, 'F');     -- Id 6

-- Courses

CREATE TABLE Courses(
Id INT PRIMARY KEY IDENTITY(1,1),
Name NVARCHAR(50) NOT NULL,
IsActive BIT NOT NULL
);

INSERT INTO Courses (Name, IsActive)
VALUES
-- Matte
('Matte', 1),           -- Id 1
('Teknik', 1),          -- Id 2
('Programmering', 1),   -- Id 3
-- NO
('Biologi', 1),         -- Id 4
('Kemi', 1),            -- Id 5
('Fysik', 0),           -- Id 6  (inaktiv, ingen lärare)
-- Språk
('Svenska', 1),         -- Id 7
('Engelska', 1),        -- Id 8
-- SO
('Historia', 1),        -- Id 9
('Samhällskunskap', 0), -- Id 10 (inaktiv, ingen lärare)
('Religion', 1),        -- Id 11
-- Idrott
('Idrott', 1);          -- Id 12

-- Staff

CREATE TABLE Staff(
Id INT PRIMARY KEY IDENTITY(1,1),
FirstName NVARCHAR(50) NOT NULL,
LastName NVARCHAR(50) NOT NULL,
SocialSecurityNumber CHAR(13) NOT NULL,
DateOfEmployment DATE NOT NULL,
Salary DECIMAL(10,2) NOT NULL,
StaffRoleId INT NOT NULL,
DepartmentId INT NOT NULL,

CONSTRAINT FK_Staff_StaffRole
FOREIGN KEY (StaffRoleId)
REFERENCES StaffRole(Id),

CONSTRAINT FK_Staff_Department
FOREIGN KEY (DepartmentId)
REFERENCES Department(Id)
);

INSERT INTO Staff (FirstName, LastName, SocialSecurityNumber, DateOfEmployment, Salary, StaffRoleId, DepartmentId)
VALUES
('Agnes', 'Nilsson', '19680617-9062', '1991-07-30', 62000, 1, 1),       -- 1. Rektor, Ledning
('Doris', 'Hedin', '19650716-4827', '1991-07-30', 44500, 2, 2),         -- 2. Lärare (Matte), Matte
('Göran', 'Bergström', '19690409-2878', '1991-07-30', 43800, 2, 5),     -- 3. Lärare (Historia), SO
('Erik', 'Pärson', '19791124-3199', '2002-08-06', 34500, 3, 7),         -- 4. Admin, Administration
('Elsa', 'Nyström', '19980226-5646', '2023-08-03', 34200, 2, 4),        -- 5. Lärare (Svenska), Språk
('Hugo', 'Lindqvist', '20000319-7316', '2025-01-15', 29800, 3, 7),      -- 6. Admin, Administration
('Bert', 'Björk', '19750728-7311', '2016-07-30', 39500, 2, 4),          -- 7. Lärare (Engelska), Språk
('Ingvar', 'Storm', '19950319-7312', '2021-07-30', 36100, 2, 6),        -- 8. Lärare (Idrott), Idrott
('Hanna', 'Mikaelsson', '19900319-7325', '2024-08-08', 37500, 4, 8),    -- 9. Studievägledare, Elevhälsa
('Greta', 'Gadd', '19670713-7326', '2006-07-30', 42300, 2, 3),          -- 10. Lärare (Biologi), NO
('Sara', 'Lundgren', '19880512-4421', '2014-08-11', 40200, 2, 2),       -- 11. Lärare (Teknik), Matte
('Oliver', 'Ekström', '19930907-6158', '2019-08-12', 37800, 2, 2),      -- 12. Lärare (Programmering), Matte
('Maria', 'Axelsson', '19810224-3367', '2010-08-09', 41600, 2, 3),      -- 13. Lärare (Kemi), NO
('Johan', 'Holmberg', '19960611-2913', '2026-08-10', 33500, 2, 5),      -- 14. Lärare (Religion), SO – nyanställd (Satt inga betyg)
('Linnea', 'Sjögren', '19920304-5184', '2018-08-13', 37200, 2, 6);      -- 15. Lärare (Idrott), Idrott

-- Classes

CREATE TABLE Classes(
Id INT PRIMARY KEY IDENTITY(1,1),
Name NVARCHAR(50) NOT NULL,
StaffId INT NOT NULL,

CONSTRAINT FK_Classes_Staff
FOREIGN KEY (StaffId)
REFERENCES Staff(Id)
);

INSERT INTO Classes (Name, StaffId)
VALUES
('Klass 1', 5), -- Ansvarig: Elsa Nyström
('Klass 2', 3), -- Ansvarig: Göran Bergström
('Klass 3', 2), -- Ansvarig: Doris Hedin
('Klass 4', 7); -- Ansvarig: Bert Björk

-- Students

CREATE TABLE Students(
Id INT PRIMARY KEY IDENTITY(1,1),
FirstName NVARCHAR(50) NOT NULL,
LastName NVARCHAR(50) NOT NULL,
SocialSecurityNumber CHAR(13) NOT NULL,
ClassId INT NOT NULL,

CONSTRAINT FK_Students_Classes
FOREIGN KEY (ClassId)
REFERENCES Classes(Id)
);


INSERT INTO Students (FirstName, LastName, SocialSecurityNumber, ClassId)
VALUES
('Noah', 'Forsberg', '20080801-1175', 1),       -- 1
('Tyra', 'Mattsson', '20080323-4483', 1),       -- 2
('Arvid', 'Sjöberg', '20080906-6111', 1),       -- 3
('Wilma', 'Strand', '20080214-3628', 1),        -- 4
('Liam', 'Åberg', '20090423-9670', 2),          -- 5
('Ella', 'Hedlund', '20090425-6682', 2),        -- 6
('Ines', 'Nilsson', '20090208-2080', 2),        -- 7
('Leo', 'Sundberg', '20090712-4751', 2),        -- 8
('Selma', 'Hägg', '20090131-8364', 2),          -- 9
('Adam', 'Lund', '20091005-2917', 2),           -- 10
('Vincent', 'Jönsson', '20100416-9130', 3),     -- 11
('Melvin', 'Gustafsson', '20101024-2533', 3),   -- 12
('Freja', 'Wikström', '20100806-7520', 3),      -- 13
('Saga', 'Lindberg', '20100514-3845', 4),       -- 14
('Oskar', 'Holm', '20101102-5176', 4),          -- 15
('Alva', 'Ek', '20100719-2469', 4),             -- 16
('Elias', 'Berg', '20100127-8538', 4),          -- 17
('Maja', 'Sandberg', '20100308-6285', 4),       -- 18
('Ellen', 'Hammar', '20100403-9182', 4),        -- 19
('Albin', 'Månsson', '20100825-2715', 4);       -- 20

-- Enrollments 

CREATE TABLE Enrollments(
Id INT PRIMARY KEY IDENTITY(1,1),
IsOngoing BIT NOT NULL,
CourseId INT NOT NULL,
StudentId INT NOT NULL,

CONSTRAINT FK_Enrollments_Courses
FOREIGN KEY (CourseId)
REFERENCES Courses(Id),

CONSTRAINT FK_Enrollments_Students
FOREIGN KEY (StudentId)
REFERENCES Students(Id)
);

INSERT INTO Enrollments (IsOngoing, CourseId, StudentId)
VALUES
-- Klass 1
(0, 1, 1),      -- 1. Noah, Matte
(0, 2, 1),      -- 2. Noah, Teknik
(0, 3, 1),      -- 3. Noah, Programmering
(0, 7, 1),      -- 4. Noah, Svenska
(0, 8, 1),      -- 5. Noah, Engelska
(0, 12, 1),     -- 6. Noah, Idrott
(0, 1, 2),      -- 7. Tyra, Matte
(0, 2, 2),      -- 8. Tyra, Teknik
(0, 3, 2),      -- 9. Tyra, Programmering
(0, 7, 2),      -- 10. Tyra, Svenska
(0, 8, 2),      -- 11. Tyra, Engelska
(0, 12, 2),     -- 12. Tyra, Idrott
(0, 1, 3),      -- 13. Arvid, Matte
(0, 2, 3),      -- 14. Arvid, Teknik
(0, 3, 3),      -- 15. Arvid, Programmering
(0, 7, 3),      -- 16. Arvid, Svenska
(0, 8, 3),      -- 17. Arvid, Engelska
(0, 12, 3),     -- 18. Arvid, Idrott
(0, 1, 4),      -- 19. Wilma, Matte
(0, 2, 4),      -- 20. Wilma, Teknik
(0, 3, 4),      -- 21. Wilma, Programmering
(0, 7, 4),      -- 22. Wilma, Svenska
(0, 8, 4),      -- 23. Wilma, Engelska
(0, 12, 4),     -- 24. Wilma, Idrott
-- Klass 2
(0, 1, 5),      -- 25. Liam, Matte
(0, 4, 5),      -- 26. Liam, Biologi
(0, 5, 5),      -- 27. Liam, Kemi
(0, 7, 5),      -- 28. Liam, Svenska
(0, 8, 5),      -- 29. Liam, Engelska
(0, 12, 5),     -- 30. Liam, Idrott
(0, 1, 6),      -- 31. Ella, Matte
(0, 4, 6),      -- 32. Ella, Biologi
(0, 5, 6),      -- 33. Ella, Kemi
(0, 7, 6),      -- 34. Ella, Svenska
(0, 8, 6),      -- 35. Ella, Engelska
(0, 12, 6),     -- 36. Ella, Idrott
(0, 1, 7),      -- 37. Ines, Matte
(0, 4, 7),      -- 38. Ines, Biologi
(0, 5, 7),      -- 39. Ines, Kemi
(0, 7, 7),      -- 40. Ines, Svenska
(0, 8, 7),      -- 41. Ines, Engelska
(0, 12, 7),     -- 42. Ines, Idrott
(0, 1, 8),      -- 43. Leo, Matte
(0, 4, 8),      -- 44. Leo, Biologi
(0, 5, 8),      -- 45. Leo, Kemi
(0, 7, 8),      -- 46. Leo, Svenska
(0, 8, 8),      -- 47. Leo, Engelska
(0, 12, 8),     -- 48. Leo, Idrott
(0, 1, 9),      -- 49. Selma, Matte
(0, 4, 9),      -- 50. Selma, Biologi
(0, 5, 9),      -- 51. Selma, Kemi
(0, 7, 9),      -- 52. Selma, Svenska
(0, 8, 9),      -- 53. Selma, Engelska
(0, 12, 9),     -- 54. Selma, Idrott
(0, 1, 10),     -- 55. Adam, Matte
(0, 4, 10),     -- 56. Adam, Biologi
(0, 5, 10),     -- 57. Adam, Kemi
(0, 7, 10),     -- 58. Adam, Svenska
(0, 8, 10),     -- 59. Adam, Engelska
(0, 12, 10),    -- 60. Adam, Idrott
-- Klass 3
(0, 1, 11),     -- 61. Vincent, Matte
(0, 7, 11),     -- 62. Vincent, Svenska
(0, 8, 11),     -- 63. Vincent, Engelska
(0, 9, 11),     -- 64. Vincent, Historia
(0, 12, 11),    -- 65. Vincent, Idrott
(0, 1, 12),     -- 66. Melvin, Matte
(0, 7, 12),     -- 67. Melvin, Svenska
(0, 8, 12),     -- 68. Melvin, Engelska
(0, 9, 12),     -- 69. Melvin, Historia
(0, 12, 12),    -- 70. Melvin, Idrott
(0, 1, 13),     -- 71. Freja, Matte
(0, 7, 13),     -- 72. Freja, Svenska
(0, 8, 13),     -- 73. Freja, Engelska
(0, 9, 13),     -- 74. Freja, Historia
(0, 12, 13),    -- 75. Freja, Idrott
-- Klass 4
(0, 1, 14),     -- 76. Saga, Matte
(0, 7, 14),     -- 77. Saga, Svenska
(0, 8, 14),     -- 78. Saga, Engelska
(1, 11, 14),    -- 79. Saga, Religion (pågående)
(0, 12, 14),    -- 80. Saga, Idrott
(0, 1, 15),     -- 81. Oskar, Matte
(0, 7, 15),     -- 82. Oskar, Svenska
(0, 8, 15),     -- 83. Oskar, Engelska
(1, 11, 15),    -- 84. Oskar, Religion (pågående)
(0, 12, 15),    -- 85. Oskar, Idrott
(0, 1, 16),     -- 86. Alva, Matte
(0, 7, 16),     -- 87. Alva, Svenska
(0, 8, 16),     -- 88. Alva, Engelska
(1, 11, 16),    -- 89. Alva, Religion (pågående)
(0, 12, 16),    -- 90. Alva, Idrott
(0, 1, 17),     -- 91. Elias, Matte
(0, 7, 17),     -- 92. Elias, Svenska
(0, 8, 17),     -- 93. Elias, Engelska
(1, 11, 17),    -- 94. Elias, Religion (pågående)
(0, 12, 17),    -- 95. Elias, Idrott
(0, 1, 18),     -- 96. Maja, Matte
(0, 7, 18),     -- 97. Maja, Svenska
(0, 8, 18),     -- 98. Maja, Engelska
(1, 11, 18),    -- 99. Maja, Religion (pågående)
(0, 12, 18),    -- 100. Maja, Idrott
(0, 1, 19),     -- 101. Ellen, Matte
(0, 7, 19),     -- 102. Ellen, Svenska
(0, 8, 19),     -- 103. Ellen, Engelska
(1, 11, 19),    -- 104. Ellen, Religion (pågående)
(0, 12, 19),    -- 105. Ellen, Idrott
(0, 1, 20),     -- 106. Albin, Matte
(0, 7, 20),     -- 107. Albin, Svenska
(0, 8, 20),     -- 108. Albin, Engelska
(1, 11, 20),    -- 109. Albin, Religion (pågående)
(0, 12, 20);    -- 110. Albin, Idrott

-- Grades

CREATE TABLE Grades(
Id INT PRIMARY KEY IDENTITY(1,1),
GradeDate DATE NOT NULL,
EnrollmentId INT NOT NULL,
GradeScoreId INT NOT NULL,
StaffId INT NOT NULL,

CONSTRAINT FK_Grades_Enrollments
FOREIGN KEY (EnrollmentId)
REFERENCES Enrollments(Id),

CONSTRAINT FK_Grades_GradeScore
FOREIGN KEY (GradeScoreId)
REFERENCES GradeScore(Id),

CONSTRAINT FK_Grades_Staff
FOREIGN KEY (StaffId)
REFERENCES Staff(Id)
);

INSERT INTO Grades (GradeDate, EnrollmentId, GradeScoreId, StaffId)
VALUES
-- Klass 1
('2026-10-02', 1, 2, 2),      -- 1. Noah, Matte: B
('2026-11-13', 2, 4, 11),     -- 2. Noah, Teknik: D
('2026-11-27', 3, 1, 12),     -- 3. Noah, Programmering: A
('2026-10-09', 4, 1, 5),      -- 4. Noah, Svenska: A
('2026-12-02', 5, 2, 7),      -- 5. Noah, Engelska: B
('2026-12-10', 6, 6, 8),      -- 6. Noah, Idrott: F
('2026-10-02', 7, 5, 2),      -- 7. Tyra, Matte: E
('2026-11-13', 8, 2, 11),     -- 8. Tyra, Teknik: B
('2026-11-27', 9, 2, 12),     -- 9. Tyra, Programmering: B
('2026-10-09', 10, 4, 5),     -- 10. Tyra, Svenska: D
('2026-12-02', 11, 3, 7),     -- 11. Tyra, Engelska: C
('2026-12-10', 12, 1, 8),     -- 12. Tyra, Idrott: A
('2026-10-02', 13, 4, 2),     -- 13. Arvid, Matte: D
('2026-11-13', 14, 4, 11),    -- 14. Arvid, Teknik: D
('2026-11-27', 15, 4, 12),    -- 15. Arvid, Programmering: D
('2026-10-09', 16, 3, 5),     -- 16. Arvid, Svenska: C
('2026-12-02', 17, 3, 7),     -- 17. Arvid, Engelska: C
('2026-12-10', 18, 3, 8),     -- 18. Arvid, Idrott: C
('2026-10-02', 19, 5, 2),     -- 19. Wilma, Matte: E
('2026-11-13', 20, 1, 11),    -- 20. Wilma, Teknik: A
('2026-11-27', 21, 3, 12),    -- 21. Wilma, Programmering: C
('2026-10-09', 22, 1, 5),     -- 22. Wilma, Svenska: A
('2026-12-02', 23, 2, 7),     -- 23. Wilma, Engelska: B
('2026-12-10', 24, 3, 8),     -- 24. Wilma, Idrott: C
-- Klass 2
('2026-10-05', 25, 6, 2),     -- 25. Liam, Matte: F
('2026-11-09', 26, 4, 10),    -- 26. Liam, Biologi: D
('2026-11-20', 27, 1, 13),    -- 27. Liam, Kemi: A
('2026-10-16', 28, 5, 5),     -- 28. Liam, Svenska: E
('2026-12-03', 29, 4, 7),     -- 29. Liam, Engelska: D
('2026-12-11', 30, 1, 8),     -- 30. Liam, Idrott: A
('2026-10-05', 31, 3, 2),     -- 31. Ella, Matte: C
('2026-11-09', 32, 1, 10),    -- 32. Ella, Biologi: A
('2026-11-20', 33, 2, 13),    -- 33. Ella, Kemi: B
('2026-10-16', 34, 1, 5),     -- 34. Ella, Svenska: A
('2026-12-03', 35, 2, 7),     -- 35. Ella, Engelska: B
('2026-12-11', 36, 4, 8),     -- 36. Ella, Idrott: D
('2026-10-05', 37, 2, 2),     -- 37. Ines, Matte: B
('2026-11-09', 38, 2, 10),    -- 38. Ines, Biologi: B
('2026-11-20', 39, 4, 13),    -- 39. Ines, Kemi: D
('2026-10-16', 40, 4, 5),     -- 40. Ines, Svenska: D
('2026-12-03', 41, 4, 7),     -- 41. Ines, Engelska: D
('2026-12-11', 42, 5, 8),     -- 42. Ines, Idrott: E
('2026-10-05', 43, 3, 2),     -- 43. Leo, Matte: C
('2026-11-09', 44, 2, 10),    -- 44. Leo, Biologi: B
('2026-11-20', 45, 3, 13),    -- 45. Leo, Kemi: C
('2026-10-16', 46, 5, 5),     -- 46. Leo, Svenska: E
('2026-12-03', 47, 1, 7),     -- 47. Leo, Engelska: A
('2026-12-11', 48, 5, 8),     -- 48. Leo, Idrott: E
('2026-10-05', 49, 4, 2),     -- 49. Selma, Matte: D
('2026-11-09', 50, 3, 10),    -- 50. Selma, Biologi: C
('2026-11-20', 51, 2, 13),    -- 51. Selma, Kemi: B
('2026-10-16', 52, 6, 5),     -- 52. Selma, Svenska: F
('2026-12-03', 53, 3, 7),     -- 53. Selma, Engelska: C
('2026-12-11', 54, 1, 8),     -- 54. Selma, Idrott: A
('2026-10-05', 55, 1, 2),     -- 55. Adam, Matte: A
('2026-11-09', 56, 5, 10),    -- 56. Adam, Biologi: E
('2026-11-20', 57, 4, 13),    -- 57. Adam, Kemi: D
('2026-10-16', 58, 5, 5),     -- 58. Adam, Svenska: E
('2026-12-03', 59, 4, 7),     -- 59. Adam, Engelska: D
('2026-12-11', 60, 3, 8),     -- 60. Adam, Idrott: C
-- Klass 3
('2026-10-06', 61, 4, 2),     -- 61. Vincent, Matte: D
('2026-10-23', 62, 2, 5),     -- 62. Vincent, Svenska: B
('2026-12-04', 63, 1, 7),     -- 63. Vincent, Engelska: A
('2026-11-18', 64, 3, 3),     -- 64. Vincent, Historia: C
('2026-12-14', 65, 3, 15),    -- 65. Vincent, Idrott: C
('2026-10-06', 66, 6, 2),     -- 66. Melvin, Matte: F
('2026-10-23', 67, 5, 5),     -- 67. Melvin, Svenska: E
('2026-12-04', 68, 6, 7),     -- 68. Melvin, Engelska: F
('2026-11-18', 69, 4, 3),     -- 69. Melvin, Historia: D
('2026-12-14', 70, 1, 15),    -- 70. Melvin, Idrott: A
('2026-10-06', 71, 1, 2),     -- 71. Freja, Matte: A
('2026-10-23', 72, 2, 5),     -- 72. Freja, Svenska: B
('2026-12-04', 73, 4, 7),     -- 73. Freja, Engelska: D
('2026-11-18', 74, 3, 3),     -- 74. Freja, Historia: C
('2026-12-14', 75, 5, 15),    -- 75. Freja, Idrott: E
-- Klass 4 (Religion är pågående och saknar betyg: id 79, 84, 89, 94, 99, 104, 109)
('2026-10-07', 76, 3, 2),     -- 76. Saga, Matte: C
('2026-10-30', 77, 2, 5),     -- 77. Saga, Svenska: B
('2026-12-07', 78, 1, 7),     -- 78. Saga, Engelska: A
('2026-12-15', 80, 2, 15),    -- 80. Saga, Idrott: B
('2026-10-07', 81, 1, 2),     -- 81. Oskar, Matte: A
('2026-10-30', 82, 4, 5),     -- 82. Oskar, Svenska: D
('2026-12-07', 83, 3, 7),     -- 83. Oskar, Engelska: C
('2026-12-15', 85, 2, 15),    -- 85. Oskar, Idrott: B
('2026-10-07', 86, 4, 2),     -- 86. Alva, Matte: D
('2026-10-30', 87, 3, 5),     -- 87. Alva, Svenska: C
('2026-12-07', 88, 2, 7),     -- 88. Alva, Engelska: B
('2026-12-15', 90, 1, 15),    -- 90. Alva, Idrott: A
('2026-10-07', 91, 3, 2),     -- 91. Elias, Matte: C
('2026-10-30', 92, 5, 5),     -- 92. Elias, Svenska: E
('2026-12-07', 93, 6, 7),     -- 93. Elias, Engelska: F
('2026-12-15', 95, 2, 15),    -- 95. Elias, Idrott: B
('2026-10-07', 96, 2, 2),     -- 96. Maja, Matte: B
('2026-10-30', 97, 1, 5),     -- 97. Maja, Svenska: A
('2026-12-07', 98, 2, 7),     -- 98. Maja, Engelska: B
('2026-12-15', 100, 3, 15),   -- 100. Maja, Idrott: C
('2026-10-07', 101, 6, 2),    -- 101. Ellen, Matte: F
('2026-10-30', 102, 3, 5),    -- 102. Ellen, Svenska: C
('2026-12-07', 103, 3, 7),    -- 103. Ellen, Engelska: C
('2026-12-15', 105, 5, 15),   -- 105. Ellen, Idrott: E
('2026-10-07', 106, 4, 2),    -- 106. Albin, Matte: D
('2026-10-30', 107, 5, 5),    -- 107. Albin, Svenska: E
('2026-12-07', 108, 3, 7),    -- 108. Albin, Engelska: C
('2026-12-15', 110, 4, 15);   -- 110. Albin, Idrott: D


-- Queries 

-- 1. All personal: namn, befattning, avdelning och antal år anställd

SELECT FirstName, LastName, StaffRole.Name AS Befattning, Department.Name AS Avdelning, DATEDIFF(DAY, DateOfEmployment, GETDATE()) / 365 AS [År anställd] FROM Staff
JOIN StaffRole
	ON Staff.StaffRoleId = StaffRole.Id

JOIN Department
	ON Staff.DepartmentId = Department.Id;


-- 2. Studenter som är registrerade på en pågående kurs men saknar betyg: namn, klass, kurs
SELECT  FirstName AS Förnamn, LastName AS Efternamn, Classes.Name AS Klass, Courses.Name AS Kurs FROM Enrollments

JOIN Students 
	ON Enrollments.StudentId = Students.Id

JOIN Classes
	ON Students.ClassId = Classes.Id

JOIN Courses 
	ON Enrollments.CourseId = Courses.Id

 LEFT JOIN Grades 
	ON Grades.EnrollmentId = Enrollments.Id

WHERE Enrollments.IsOngoing = 1
	AND Grades.GradeScoreId IS NULL;


-- 3. Per avdelning: total månatlig lönekostnad, medellön och antal anställda, i samma query

SELECT Department.Name AS Avdelning, SUM(Salary) AS [Total lön], AVG(Salary) AS Medellön, COUNT(Staff.DepartmentId) AS [Total anställda] FROM Staff

JOIN Department
	ON Staff.DepartmentId = Department.Id

GROUP BY Department.Name;


-- 4. Alla lärare och hur många betyg varje lärare har satt, även lärare med 0 betyg

SELECT FirstName AS Förnamn, LastName AS Efternamn, COUNT(Grades.Id) AS [Antal betyg] FROM Staff

JOIN StaffRole
	ON Staff.StaffRoleId = StaffRole.Id

LEFT JOIN Grades
	ON Grades.StaffId = Staff.Id

WHERE StaffRole.Name = 'Lärare'

GROUP BY Staff.FirstName, Staff.LastName;

