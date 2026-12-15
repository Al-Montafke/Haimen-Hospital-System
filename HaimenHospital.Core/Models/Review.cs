using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Models
{
    public class Review
    {
        public Guid ReviewId { get; set; } = Guid.NewGuid();
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }

        public string Description { get; set; } = "";

        // Filled in by the repository for the admin's list; not columns of the Reviews table
        public string DoctorName { get; set; } = "";
        public string PatientName { get; set; } = "";
        public DateTime? VisitDate { get; set; }   // the patient's latest completed visit with this doctor

        private int _stars;
        public int Stars
        {
            get => _stars;
            set => _stars = value is >= 1 and <= 5
                ? value
                : throw new ArgumentOutOfRangeException(nameof(Stars), "Stars must be 1 to 5");
        }
    }
}
