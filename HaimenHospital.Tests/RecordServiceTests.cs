using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace HaimenHospital.Tests
{
    public class RecordServiceTests
    {
        private readonly FakeRecordRepository _repo = new();
        private readonly RecordService _service;
        private readonly Guid _sara = Guid.NewGuid();
        private readonly Guid _doctor = Guid.NewGuid();
        private static readonly DateTime Today = new(2026, 12, 13, 10, 0, 0);

        public RecordServiceTests() => _service = new RecordService(_repo);

        private PatientRecord SavedRecord() => _service.Save(null, _sara, _doctor, "Asthma", "Inhaler", "", Today);

        [Fact]
        public void Save_NoRecordYet_CreatesOne()
        {
            var saved = SavedRecord();
            var stored = Assert.Single(_repo.Items);
            Assert.Equal(saved.RecordId, stored.RecordId);
            Assert.Equal(_doctor, stored.DoctorId);
        }

        [Fact]
        public void Save_SelectedRecord_UpdatesInsteadOfAdding()
        {
            var first = SavedRecord();
            _service.Save(first, _sara, _doctor, "Asthma, improving", "Inhaler", "", Today.AddDays(7));
            var stored = Assert.Single(_repo.Items);
            Assert.Equal("Asthma, improving", stored.Diagnoses);
        }

        [Fact]
        public void Save_EmptyDiagnoses_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => _service.Save(null, _sara, _doctor, "   ", "", "", Today));
            Assert.Empty(_repo.Items);
        }

        [Fact]
        public void ForDoctor_LeavesOutOtherDoctorsRecords()
        {
            var mine = SavedRecord();
            _service.Save(null, _sara, Guid.NewGuid(), "Migraine", "", "", Today);
            var record = Assert.Single(_service.ForDoctor(_doctor));
            Assert.Equal(mine.RecordId, record.RecordId);
        }

        [Fact]
        public void ForDoctor_NewestFirst()
        {
            var older = SavedRecord();
            var newer = _service.Save(null, _sara, _doctor, "Migraine", "", "", Today.AddDays(1));
            Assert.Equal(new[] { newer.RecordId, older.RecordId }, _service.ForDoctor(_doctor).Select(r => r.RecordId));
        }

        [Fact]
        public void Attach_BeforeTheRecordExists_Throws() =>
            Assert.Throws<InvalidOperationException>(() => _service.Attach(null, "scan.pdf", new byte[10], ""));

        [Fact]
        public void Attach_FormatNotAllowed_Throws()
        {
            var record = SavedRecord();
            Assert.Throws<InvalidOperationException>(() => _service.Attach(record, "virus.exe", new byte[10], ""));
            Assert.Empty(record.Attachments);
        }

        [Fact]
        public void Attach_FileOver10MB_Throws()
        {
            var record = SavedRecord();
            Assert.Throws<InvalidOperationException>(() =>
                _service.Attach(record, "scan.pdf", new byte[RecordService.MaxFileBytes + 1], ""));
        }

        [Fact]
        public void ContentOf_GivesBackTheBytesThatWereAttached()
        {
            var bytes = new byte[] { 1, 2, 3 };
            var a = _service.Attach(SavedRecord(), "note.txt", bytes, "");
            Assert.Equal(bytes, _service.ContentOf(a));
        }

        [Fact]
        public void ContentOf_RemovedFile_Throws()
        {
            var record = SavedRecord();
            var a = _service.Attach(record, "note.txt", new byte[] { 1 }, "");
            _service.RemoveAttachment(record, a);
            Assert.Throws<InvalidOperationException>(() => _service.ContentOf(a));
        }

        [Fact]
        public void Attach_AddsToTheRecord()
        {
            var record = SavedRecord();
            _service.Attach(record, "blood-test.pdf", new byte[2048], "Full blood count");
            var a = Assert.Single(record.Attachments);
            Assert.Equal("pdf", a.Format);
            Assert.Equal(2048, a.SizeBytes);
            Assert.True(_repo.Files.ContainsKey(a.AttachmentId));
        }

        [Theory]
        [InlineData(Role.Doctor, true)]
        [InlineData(Role.Receptionist, false)]
        [InlineData(Role.Patient, false)]
        [InlineData(Role.Admin, false)]
        public void CanEdit_OnlyADoctor(Role role, bool expected) =>
            Assert.Equal(expected, RecordService.CanEdit(role));
    }
}
