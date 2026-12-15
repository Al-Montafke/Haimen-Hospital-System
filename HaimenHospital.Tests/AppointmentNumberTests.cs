using HaimenHospital.Core.Models;

namespace HaimenHospital.Tests
{
    public class AppointmentNumberTests
    {
        private readonly Appointment _visit = new() { AppointmentId = Guid.Parse("3f2a9c1e-7b4d-4e8a-9c15-2d6e0b8f41aa") };

        [Fact]
        public void Number_IsAptAndTheFirstFourOfTheId() => Assert.Equal("APT-3F2A", _visit.Number);

        [Fact]
        public void NumberMatches_IgnoresCapitalsAndSpaces() => Assert.True(_visit.NumberMatches("  apt-3f2a "));

        [Fact]
        public void NumberMatches_RefusesAWrongOrEmptyNumber()
        {
            Assert.False(_visit.NumberMatches("APT-3F2B"));
            Assert.False(_visit.NumberMatches(""));
        }
    }
}
