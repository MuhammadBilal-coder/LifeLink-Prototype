namespace LifeLinkPrototype.Models
{
    public class Donor
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string BloodGroup { get; set; } = "O+";
        public string City { get; set; } = "Lahore";
        public bool Verified { get; set; } = true;
        public bool Available { get; set; } = true;
        public int LastDonationDaysAgo { get; set; } = 30;
        public string PhoneMasked { get; set; } = "03xx-xxxxxxx";
    }
}
