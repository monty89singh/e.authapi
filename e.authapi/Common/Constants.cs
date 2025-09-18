namespace e.authapi.Common
{
    public static class Constants
    {
        public static class Auth
        {
            public const string DefaultSchema = "Bearer";
            public const string DefaultAuthenticationScheme = "JWT_OR_COOKIE";
            public const string AdminRole = "Admin";
            public const string UserRole = "User";
        }

        public static class ErrorMessages
        {
            public const string InvalidCredentials = "Invalid username or password";
            public const string Unauthorized = "You are not authorized to perform this action";
            public const string NotFound = "Resource not found";
        }
    }
}