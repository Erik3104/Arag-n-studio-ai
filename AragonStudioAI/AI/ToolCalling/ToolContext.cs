using AragonStudioAI.Context;
using AragonStudioAI.Revit.Context;

namespace AragonStudioAI.AI.ToolCalling
{
    public class ToolContext
    {
        public UserContext User { get; }
        public SessionContext Session { get; }
        public ProjectContext Project { get; }
        public RevitContext Revit { get; }
        public ConversationContext Conversation { get; }

        public ToolContext(
            UserContext user,
            SessionContext session,
            ProjectContext project,
            RevitContext revit,
            ConversationContext conversation)
        {
            User = user;
            Session = session;
            Project = project;
            Revit = revit;
            Conversation = conversation;
        }
    }
}