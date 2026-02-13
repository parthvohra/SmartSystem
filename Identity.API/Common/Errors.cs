namespace Identity.API.Common
{
    public static class LoginError
    {
        public const string InvalidPassword = "Invalid Password";
        public const string UserNotFound = "User Not Found";
        public const string UserNotActive = "User Not Active";
        public const string TokenGenerationFailed = "Token Generation Failed";
    }
}
