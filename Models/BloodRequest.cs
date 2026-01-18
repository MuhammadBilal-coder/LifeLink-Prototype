namespace LifeLinkPrototype.Models
{
    public class BloodRequest
    {
        public int Id { get; set; }
        public string PatientName { get; set; } = "";
        public string BloodGroup { get; set; } = "A+";
        public string City { get; set; } = "Lahore";
        public string Hospital { get; set; } = "City Hospital";
        public int Units { get; set; } = 2;
        public string Urgency { get; set; } = "Emergency"; // Emergency / Regular
        public string Status { get; set; } = "Pending"; // Pending / Approved / Matched / Completed
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Notes { get; set; } = "";
    }
}
