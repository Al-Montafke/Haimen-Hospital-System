IF DB_ID(N'HaimenHospital') IS NULL
	CREATE DATABASE HaimenHospital;

GO
USE HaimenHospital;
GO

DROP TABLE IF EXISTS BugReports, InfoUpdateRequests, UserWarnings, Reviews,
					 Attachments, PatientRecords, Appointments, DoctorSchedule, Doctors, Users;

GO

CREATE TABLE Users (
	UserId			UNIQUEIDENTIFIER	NOT NULL PRIMARY KEY,
	Role			NVARCHAR(20)		NOT NULL CHECK (Role IN (N'Patient', N'Doctor', N'Receptionist', N'Admin')),
	Name			NVARCHAR(100)		NOT NULL,
	NationalId		NVARCHAR(20)		NOT NULL UNIQUE,
	Gender			NVARCHAR(20)		NOT NULL DEFAULT N'',
	Email			NVARCHAR(256)		NOT NULL UNIQUE,
	Birthday		DATE				NULL,
	Ethnicity		NVARCHAR(50)		NOT NULL DEFAULT N'',
	PasswordHash	NVARCHAR(200)		NULL, -- Won't be assigned until a patient registered by a receptionist sets a password
	CreatedAt		DATETIME2			NOT NULL DEFAULT SYSDATETIME()
);

CREATE TABLE Doctors (
	UserId			UNIQUEIDENTIFIER	NOT NULL PRIMARY KEY
					REFERENCES Users (UserId) ON DELETE CASCADE,
	Speciality		NVARCHAR(100)		NOT NULL,
	ExperienceYears	INT					NOT NULL CHECK (ExperienceYears >= 0),
	Room			INT					NOT NULL,
	PhotoPath		NVARCHAR(260)		NULL
);

CREATE TABLE DoctorSchedule (
	DoctorId		UNIQUEIDENTIFIER	NOT NULL REFERENCES Doctors (UserId) ON DELETE CASCADE,
	Day				TINYINT				NOT NULL CHECK (Day BETWEEN 0 and 6), -- In respect to C# DayOfWeek where 0 is Sunday
	StartTime		TIME(0)				NOT NULL,
	EndTime			TIME(0)				NOT NULL,
	PRIMARY KEY (DoctorId, Day, StartTime),
	CHECK (StartTime < EndTime)
);

CREATE TABLE Appointments (
	AppointmentId			UNIQUEIDENTIFIER	NOT NULL PRIMARY KEY,
	PatientId				UNIQUEIDENTIFIER	NOT NULL REFERENCES Users (UserId),
	DoctorId				UNIQUEIDENTIFIER	NOT NULL REFERENCES Doctors (UserId),
	BookedByReceptionistId	UNIQUEIDENTIFIER	NULL REFERENCES Users (UserId),
	Date					DATETIME2(0)		NOT NULL,
	Reason					NVARCHAR(500)		NOT NULL DEFAULT N'',
	BookedAt				DATETIME2(0)		NOT NULL DEFAULT SYSDATETIME(),
	Status					NVARCHAR(20)		NOT NULL DEFAULT N'Booked'
							CHECK (Status IN (N'Booked', N'Rescheduled', N'Cancelled', N'Completed'))
);

CREATE TABLE PatientRecords (
	RecordId		UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
	PatientId		UNIQUEIDENTIFIER NOT NULL REFERENCES Users (UserId),
	DoctorId		UNIQUEIDENTIFIER NOT NULL REFERENCES Doctors (UserId),
	Diagnoses		NVARCHAR(MAX)	 NOT NULL DEFAULT N'',
	Prescription	NVARCHAR(MAX)	 NOT NULL DEFAULT N'',
	Notes			NVARCHAR(MAX)	 NOT NULL DEFAULT N'',
	Date			DATETIME2(0)	 NOT NULL DEFAULT SYSDATETIME()
);

CREATE TABLE Attachments (
	AttachmentId	UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
	RecordId		UNIQUEIDENTIFIER NOT NULL REFERENCES PatientRecords (RecordId) ON DELETE CASCADE,
	Name			NVARCHAR(260)	 NOT NULL,
	SizeBytes		BIGINT			 NOT NULL CHECK (SizeBytes >= 0),
	Format			NVARCHAR(20)	 NOT NULL,
	Description		NVARCHAR(500)	 NOT NULL DEFAULT N'',
	Content			VARBINARY(MAX)	 NULL
);

CREATE TABLE Reviews (
	ReviewId		UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
	PatientId		UNIQUEIDENTIFIER NOT NULL REFERENCES Users (UserId),
	DoctorId		UNIQUEIDENTIFIER NOT NULL REFERENCES Doctors (UserId),
	Stars			TINYINT			 NOT NULL CHECK (Stars BETWEEN 1 AND 5),
	Description		NVARCHAR(1000)	 NOT NULL DEFAULT N''
);

CREATE TABLE UserWarnings (
	WarningId		UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
	AdminId			UNIQUEIDENTIFIER NOT NULL REFERENCES Users (UserId),
	UserId			UNIQUEIDENTIFIER NOT NULL REFERENCES Users (UserId),
	Reason			NVARCHAR(200)	 NOT NULL,
	Message			NVARCHAR(1000)	 NOT NULL,
	SentAt			DATETIME2(0)	 NOT NULL DEFAULT SYSDATETIME()
);

CREATE TABLE InfoUpdateRequests (
	RequestId		UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
	AdminId			UNIQUEIDENTIFIER NOT NULL REFERENCES Users (UserId),
	UserId			UNIQUEIDENTIFIER NOT NULL REFERENCES Users (UserId),
	Subject			NVARCHAR(200)	 NOT NULL,
	RequestedAt		DATETIME2(0)	 NOT NULL DEFAULT SYSDATETIME(),
	DueDate			DATETIME2(0)	 NOT NULL,
	Status			NVARCHAR(20)	 NOT NULL DEFAULT N'Pending'
					CHECK (Status IN (N'Pending', N'Completed', N'Overdue'))
);

CREATE TABLE BugReports (
	BugId			UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
	ReporterId		UNIQUEIDENTIFIER NOT NULL REFERENCES Users (UserId),
	Description		NVARCHAR(2000)	 NOT NULL,
	ReportedAt		DATETIME2(0)	 NOT NULL DEFAULT SYSDATETIME(),
	Status			NVARCHAR(20)	 NOT NULL DEFAULT N'Open'
					CHECK (Status IN (N'Open', N'InProgress', N'Fixed'))
);

CREATE INDEX IX_Appointments_Doctor_Date ON Appointments (DoctorId, Date);
CREATE INDEX IX_Appointments_Patient	 ON Appointments (PatientId);
CREATE INDEX IX_PatientRecords_Patient	 ON PatientRecords (PatientId);
GO