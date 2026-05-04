namespace Login_Signup
{
    // Simple app-wide session holder for the currently authenticated user.
    public static class Session
    {
        public static int? UserId { get; set; }
        public static string? Email { get; set; }
        public static string FirstName { get; set; } = string.Empty;
        public static string LastName { get; set; } = string.Empty;
        public static string Role { get; set; } = string.Empty;
    }
}