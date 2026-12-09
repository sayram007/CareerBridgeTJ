namespace CareerBridgeTJ.Models
{
    public class Job
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Company { get; set; } = "";
        public string Location { get; set; } = "";
        public string Salary { get; set; } = "";
        public string Experience { get; set; } = "";
        public string WorkType { get; set; } = "";
        public string Description { get; set; } = "";
        public string Requirements { get; set; } = "";
        public string Responsibilities { get; set; } = "";
    }
}