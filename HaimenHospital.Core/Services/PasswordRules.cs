namespace HaimenHospital.Core.Services
{
    // The one definition of a good enough password, shared by the screens and the services
    public static class PasswordRules
    {
        public const string Message = "Use 8+ characters with a letter and a number";

        public static bool IsStrong(string password) =>
            password.Length >= 8 && password.Any(char.IsLetter) && password.Any(char.IsDigit);
    }
}
