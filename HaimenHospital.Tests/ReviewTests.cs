using System;
using System.Collections.Generic;
using System.Text;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Tests
{
    public class ReviewTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public void Stars_OutsideOneToFive_Throws(int stars) =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new Review { Stars = stars });

        [Fact]
        public void Stars_AcceptsFive()
        {
            var p = new Review { Stars = 5 };
            Assert.Equal(5, p.Stars);
        }
    }
}
