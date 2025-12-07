namespace Fyp_core_backend.Models
{
    public class UpdateWorkflowProcessItemDto
    {
        public required string Name { get; set; }
        public required Guid WorkflowProcessId { get; set; }
        public required DateTime CreateDate { get; set; }
        public required string SubComponentCode { get; set; }
    }
}
