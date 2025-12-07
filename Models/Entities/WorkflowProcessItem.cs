namespace Fyp_core_backend.Models.Entities
{
    public class WorkflowProcessItem//
    {
        public Guid Id { get; set; }
        public required Guid WorkflowProcessId { get; set; }
        public required DateTime CreateDate { get; set; }
        public required string SubComponentCode { get; set; }
        public required string Name { get; set; }
    }
}
