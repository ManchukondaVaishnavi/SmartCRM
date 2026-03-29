namespace SmartCRM.Api.Models
{
    public class Lead
    {
        public int LeadId { get; set; }
        public string Name { get; set; }=string.Empty;
        public string Email { get; set; }= string.Empty;
        public string Phone { get; set; } = string.Empty;
        public LeadStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public enum LeadStatus
    {
        New=0,
    }
}