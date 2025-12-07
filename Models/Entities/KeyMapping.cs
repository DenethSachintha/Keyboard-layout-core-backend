namespace Fyp_core_backend.Models.Entities
{
    public class KeyMapping
    {
        public Guid Id { get; set; }
        public required Guid WorkflowProcessItemId { get; set; }
        public required string SystemKey { get; set; }
        public required string VirtualKey { get; set; }
        public string? SystemShift { get; set; }
        public string? VirtualShift { get; set; }
        public required int OrderId { get; set; }
    }
}
