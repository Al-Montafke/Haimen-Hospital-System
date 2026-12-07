using System;
using System.Collections.Generic;
using System.Text;
using HaimenHospital.Core.Services;

namespace HaimenHospital.Tests
{
    public class PasswordHasherTests
    {    
        [Fact]
        public void Verify_ReturnsTrue_ForTheCorrectPassword()
        {
            string stored = PasswordHasher.Hash("Secret123!");
            Assert.True(PasswordHasher.Verify("Secret123!",  stored));
        }

        [Fact]
        public void Verify_ReturnsFlase_ForAWrongPassword()
        {
            string stored = PasswordHasher.Hash("Secret123!");
            Assert.False(PasswordHasher.Verify("secret123!", stored));
        }

        [Fact]
        public void Hash_GivesDifferentResults_ForTheSamePassword()
        {
            Assert.NotEqual(PasswordHasher.Hash("Secret123!"), PasswordHasher.Hash("Secret123!"));
        }

        [Fact]
        public void Hash_Uses600000Iterations()
        {
            Assert.StartsWith("600000.", PasswordHasher.Hash("Secret123!"));
        }
    }
}
