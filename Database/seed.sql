USE HaimenHospital;
GO

DECLARE @pw NVARCHAR(200) = N'600000.z94QhLB9DliDwN9o/d6syA==.1vLb1JFy+syrZd/C0RVuWo3+hv2P/nCDoC2dA8zuneY=';

DECLARE @admin		UNIQUEIDENTIFIER = 'A0000000-0000-0000-0000-000000000001';
DECLARE @recep		UNIQUEIDENTIFIER = 'B0000000-0000-0000-0000-000000000001';
DECLARE @drAmina	UNIQUEIDENTIFIER = 'D0000000-0000-0000-0000-000000000001';
DECLARE @drOmar		UNIQUEIDENTIFIER = 'D0000000-0000-0000-0000-000000000002';
DECLARE @sara		UNIQUEIDENTIFIER = 'C0000000-0000-0000-0000-000000000001';
DECLARE @yusuf		UNIQUEIDENTIFIER = 'C0000000-0000-0000-0000-000000000002';
DECLARE @rec1		UNIQUEIDENTIFIER = 'E0000000-0000-0000-0000-000000000001';

INSERT INTO Users (UserId, Role, Name, NationalId, Gender, Email, Birthday, Ethnicity, PasswordHash) VALUES
 (@admin,   N'Admin',        N'Layla Haddad',   N'784-1985-1000001-1', N'Female', N'admin@haimen.test',     '1985-03-14', N'Emirati',  @pw),
 (@recep,   N'Receptionist', N'Khalid Mansour', N'784-1992-1000002-2', N'Male',   N'reception@haimen.test', '1992-07-02', N'Jordanian', @pw),
 (@drAmina, N'Doctor',       N'Dr Amina Saleh', N'784-1980-1000003-3', N'Female', N'amina@haimen.test',     '1980-11-21', N'Emirati',  @pw),
 (@drOmar,  N'Doctor',       N'Dr Omar Farouk', N'784-1976-1000004-4', N'Male',   N'omar@haimen.test',      '1976-05-09', N'Egyptian', @pw),
 (@sara,    N'Patient',      N'Sara Ahmed',     N'784-2001-1000005-5', N'Female', N'sara@haimen.test',      '2001-01-30', N'Emirati',  @pw),
 (@yusuf,   N'Patient',      N'Yusuf Karim',    N'784-1998-1000006-6', N'Male',   N'yusuf@haimen.test',     '1998-09-17', N'Syrian',   NULL);  -- registered by reception, no password yet

INSERT INTO Doctors (UserId, Speciality, ExperienceYears, Room) VALUES
 (@drAmina, N'Cardiology',		 15, 204),
 (@drOmar,	N'General Practice', 22, 110);

INSERT INTO DoctorSchedule (DoctorId, Day, StartTime, EndTime) VALUES
 (@drAmina, 1, '09:00', '13:00'), (@drAmina, 1, '14:00', '17:00'),
 (@drAmina, 3, '09:00', '13:00'), 
 (@drOmar,  1, '08:00', '16:00'), (@drOmar,  2, '08:00', '16:00'),
 (@drOmar,  4, '08:00', '16:00');

INSERT INTO Appointments (AppointmentId, PatientId, DoctorId, BookedByReceptionistId, Date, Reason, Status) VALUES
 (NEWID(), @sara, @drAmina, NULL,	'2026-12-14 10:00', N'Chest pain follow-up', N'Booked'),
 (NEWID(), @sara, @drOmar, NULL,	'2026-11-30 09:00', N'Flu symptoms',		 N'Completed'),
 (NEWID(), @yusuf, @drOmar, @recep, '2026-12-15 11:00', N'Annual check-up',		 N'Booked');

INSERT INTO PatientRecords (RecordId, PatientId, DoctorId, Diagnoses, Prescription, Notes, Date) VALUES
 (@rec1, @sara, @drOmar, N'Seasonal influenza', N'Paracetamol 500 mg, 3x daily for 5 days', N'Rest and fluids', '2026-11-30 09:30');

INSERT INTO Attachments (AttachmentId, RecordId, Name, SizeBytes, Format, Description) VALUES
 (NEWID(), @rec1, N'blood-test-2026-11-30.pdf', 184320, N'pdf', N'Full blood count');

INSERT INTO Reviews (ReviewId, PatientId, DoctorId, Stars, Description) VALUES
 (NEWID(), @sara, @drOmar, 5, N'Quick and clear explanation.');

INSERT INTO UserWarnings (WarningId, AdminId, UserId, Reason, Message) VALUES
 (NEWID(), @admin, @yusuf, N'Missed appointment', N'You missed your appointment on 1 Dec without cancelling.');

INSERT INTO InfoUpdateRequests (RequestId, AdminId, UserId, Subject, DueDate) VALUES
 (NEWID(), @admin, @sara, N'Please confirm your email address', '2026-12-20');

INSERT INTO BugReports (BugId, ReporterId, Description, Status) VALUES
 (NEWID(), @sara, N'Booking page did not refresh after cancelling.', N'Open');
GO
