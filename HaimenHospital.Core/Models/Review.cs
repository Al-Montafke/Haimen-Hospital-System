using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Models
{
    public class Review
    {
        public Guid ReviewId { get; set; } = Guid.NewGuid();
        public Guid PatientId { get; set; } = Guid.NewGuid();
        public Guid DoctorId { get; set; } = Guid.NewGuid();

        public string Description { get; set; } = "";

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
