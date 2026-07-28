using System;

namespace AragonStudioAI.Context
{
    public class SessionContext
    {
        public string SessionId { get; set; } = Guid.NewGuid().ToString();
        public bool IsAuthenticated { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime? SessionStart { get; set; } = DateTime.Now;
    }
}