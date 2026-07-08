CREATE DATABASE EventDb;

USE EventDb;

CREATE TABLE UserInfo
(
 EmailId VARCHAR(100) PRIMARY KEY,
 UserName VARCHAR(50) NOT NULL CHECK (LEN(UserName) BETWEEN 1 AND 50),
 Role VARCHAR(20) NOT NULL CHECK (Role IN ('Admin','Participant')),
 Password VARCHAR(20) NOT NULL CHECK (LEN(Password) BETWEEN 6 AND 20)
);

CREATE TABLE EventDetails
(
 EventId INT PRIMARY KEY,
 EventName VARCHAR(50) NOT NULL,
 EventCategory VARCHAR(50) NOT NULL,
 EventDate DATETIME NOT NULL,
 Description VARCHAR(200) NULL,
 Status VARCHAR(10) CHECK (Status IN ('Active','In-Active'))
);

CREATE TABLE SpeakersDetails
(
 SpeakerId INT PRIMARY KEY,
 SpeakerName VARCHAR(50) NOT NULL
);

CREATE TABLE SessionInfo
(
 SessionId INT PRIMARY KEY,
 EventId INT NOT NULL,
 SessionTitle VARCHAR(50) NOT NULL,
 SpeakerId INT NOT NULL,
 Description VARCHAR(200),
 SessionStart DATETIME NOT NULL,
 SessionEnd DATETIME NOT NULL,
 SessionUrl VARCHAR(200),

 CONSTRAINT FK_Event
 FOREIGN KEY (EventId)
 REFERENCES EventDetails(EventId),

 CONSTRAINT FK_Speaker
 FOREIGN KEY (SpeakerId)
 REFERENCES SpeakersDetails(SpeakerId)
);

CREATE TABLE ParticipantEventDetails
(
 Id INT PRIMARY KEY,
 ParticipantEmailId VARCHAR(100) NOT NULL,
 EventId INT NOT NULL,
 SessionId INT NOT NULL,
 IsAttended BIT CHECK (IsAttended IN (0,1)),

 CONSTRAINT FK_User
 FOREIGN KEY (ParticipantEmailId)
 REFERENCES UserInfo(EmailId),

 CONSTRAINT FK_EventParticipant
 FOREIGN KEY (EventId)
 REFERENCES EventDetails(EventId),

 CONSTRAINT FK_SessionParticipant
 FOREIGN KEY (SessionId)
 REFERENCES SessionInfo(SessionId)
);

INSERT INTO UserInfo VALUES
('ajay@mail.com','Ajay','Admin','pass123'),
('vijay@mail.com','Vijay','Participant','pass456');

INSERT INTO EventDetails VALUES
(1,'AI Conference','Technology','2025-07-20','AI trends','Active'),
(2,'Cloud Summit','Technology','2025-08-10','Cloud computing','Active');

INSERT INTO SpeakersDetails VALUES
(101,'Dr. Sharma'),
(102,'Mr. Kumar');

INSERT INTO SessionInfo VALUES
(201,1,'AI Future',101,'AI innovations','2025-07-20 10:00','2025-07-20 11:00','ai.com'),
(202,2,'Cloud Security',102,'Security topics','2025-08-10 12:00','2025-08-10 13:00','cloud.com');

INSERT INTO ParticipantEventDetails VALUES
(1,'vijay@mail.com',1,201,1);

SELECT * FROM UserInfo;

SELECT * FROM EventDetails;

SELECT * FROM SpeakersDetails;

SELECT * FROM SessionInfo;

SELECT * FROM ParticipantEventDetails;