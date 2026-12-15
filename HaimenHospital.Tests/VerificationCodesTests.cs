using HaimenHospital.Core.Services;

namespace HaimenHospital.Tests
{
    public class VerificationCodesTests
    {
        private readonly VerificationCodes _codes = new();
        private static readonly DateTime Now = new(2026, 12, 15, 10, 0, 0);
        private const string Email = "sara@haimen.test";

        // A six-digit code that is definitely not the right one
        private static string Wrong(string code) => code == "000000" ? "111111" : "000000";

        [Fact]
        public void Use_TheRightCode_WorksOnlyOnce()
        {
            var code = _codes.Create(Email, Now);

            Assert.True(_codes.Use(Email, code, Now.AddMinutes(9)));
            Assert.False(_codes.Use(Email, code, Now.AddMinutes(9)));   // already used
        }

        [Fact]
        public void Use_AfterTenMinutes_IsRefused()
        {
            var code = _codes.Create(Email, Now);

            Assert.False(_codes.Use(Email, code, Now.AddMinutes(10)));
        }

        [Fact]
        public void Use_AWrongCode_IsRefused_AndTheRightOneStillWorks()
        {
            var code = _codes.Create(Email, Now);

            Assert.False(_codes.Use(Email, Wrong(code), Now));
            Assert.True(_codes.Use(Email, code, Now));
        }

        [Fact]
        public void Use_AfterFiveWrongGuesses_TheCodeIsGone()
        {
            var code = _codes.Create(Email, Now);
            for (int i = 0; i < 5; i++) _codes.Use(Email, Wrong(code), Now);

            Assert.False(_codes.Use(Email, code, Now));                 // even the right code is refused now
        }
    }
}
