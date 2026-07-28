namespace AragonStudioAI.Context
{
    public class UserContext
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsLoggedIn => !string.IsNullOrEmpty(UserId);
    }
}