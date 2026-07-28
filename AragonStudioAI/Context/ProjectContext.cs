namespace AragonStudioAI.Context
{
    public class ProjectContext
    {
        public string ProjectName { get; set; } = string.Empty;
        public string ProjectPath { get; set; } = string.Empty;
        public string DocumentId { get; set; } = string.Empty;
        public bool IsProjectOpen => !string.IsNullOrEmpty(ProjectName);
    }
}