

USE EventDb;

CREATE TABLE UserInfo (
    EmailId VARCHAR(100) PRIMARY KEY,
    UserName VARCHAR(100) NOT NULL,
    Role VARCHAR(50) NOT NULL,
    Password VARCHAR(100) NOT NULL
);
INSERT INTO UserInfo VALUES
('vijay@gmail.com','vijay','Organizer','pass123'),
('luna@gmail.com','Dr Smith','Speaker','abc123'),
('rahul@gmail.com','Rahul','Participant','xyz123');

CREATE TABLE Event (
    EventId INT AUTO_INCREMENT PRIMARY KEY,
    EventName VARCHAR(150) NOT NULL,
    EventDate DATE NOT NULL,
    Location VARCHAR(150),
    CreatedBy VARCHAR(100),
    FOREIGN KEY (CreatedBy) REFERENCES UserInfo(EmailId)
);

DESCRIBE Event;

INSERT INTO Event(EventName, EventDate, Location, CreatedBy)
VALUES
('Tech Conference','2026-05-10','Hyderabad','vijay@gmail.com'),
('AI Summit','2026-06-12','Bangalore','vijay@gmail.com');


SELECT * FROM Event;


CREATE TABLE Speaker (
    SpeakerId INT AUTO_INCREMENT PRIMARY KEY,
    SpeakerName VARCHAR(100),
    EmailId VARCHAR(100),
    Expertise VARCHAR(150)
);


INSERT INTO Speaker(SpeakerName, EmailId, Expertise)
VALUES
('Dr Smith','luna@gmail.com','Artificial Intelligence'),
('Prof John','john@gmail.com','Cyber Security');


CREATE TABLE Session (
    SessionId INT AUTO_INCREMENT PRIMARY KEY,
    SessionTitle VARCHAR(150),
    EventId INT,
    SpeakerId INT,
    SessionTime TIME,
    FOREIGN KEY (EventId) REFERENCES Event(EventId),
    FOREIGN KEY (SpeakerId) REFERENCES Speaker(SpeakerId)
);

INSERT INTO Session(SessionTitle, EventId, SpeakerId, SessionTime)
VALUES
('Future of AI',1,1,'10:00:00'),
('Cyber Security Trends',2,2,'11:30:00');


CREATE TABLE ParticipantRegistration (
    RegistrationId INT AUTO_INCREMENT PRIMARY KEY,
    EmailId VARCHAR(100),
    SessionId INT,
    RegistrationDate DATE,
    FOREIGN KEY (EmailId) REFERENCES UserInfo(EmailId),
    FOREIGN KEY (SessionId) REFERENCES Session(SessionId)
);

INSERT INTO ParticipantRegistration(EmailId, SessionId, RegistrationDate)
VALUES
('rahul@gmail.com',1,'2026-03-04');
SELECT * FROM UserInfo;

CREATE DATABASE LibraryDb;
USE LibraryDb;
CREATE TABLE Members (
    MemberId INT AUTO_INCREMENT PRIMARY KEY,
    MemberName VARCHAR(100),
    Email VARCHAR(100),
    Phone VARCHAR(20),
    JoinDate DATETIME
);

INSERT INTO Members(MemberName, Email, Phone, JoinDate)
VALUES
('Rahul','rahul@gmail.com','9876543210',NOW()),
('Anita','anita@gmail.com','9123456789',NOW());


CREATE TABLE Books (
    BookId INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(150),
    Author VARCHAR(100),
    Category VARCHAR(100),
    PublishedYear INT
);

INSERT INTO Books(Title, Author, Category, PublishedYear)
VALUES
('Clean Code','Robert Martin','Programming',2008),
('Database System Concepts','Silberschatz','Database',2010);


CREATE TABLE Librarians (
    LibrarianId INT AUTO_INCREMENT PRIMARY KEY,
    LibrarianName VARCHAR(100),
    Email VARCHAR(100)
);
INSERT INTO Librarians(LibrarianName, Email)
VALUES
('vijay','vijay@library.com');


CREATE TABLE BorrowRecords (
    BorrowId INT AUTO_INCREMENT PRIMARY KEY,
    MemberId INT,
    BookId INT,
    BorrowDate DATETIME,
    ReturnDate DATETIME,
    FOREIGN KEY (MemberId) REFERENCES Members(MemberId),
    FOREIGN KEY (BookId) REFERENCES Books(BookId)
);

INSERT INTO BorrowRecords(MemberId, BookId, BorrowDate, ReturnDate)
VALUES
(1,1,NOW(),NULL),
(2,2,NOW(),NULL);

SELECT * FROM Members;
SELECT * FROM Books;
SELECT * FROM BorrowRecords;


