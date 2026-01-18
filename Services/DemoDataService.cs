using LifeLinkPrototype.Models;

namespace LifeLinkPrototype.Services
{
    public class DemoDataService
    {
        public List<Donor> Donors { get; } = new();
        public List<BloodRequest> Requests { get; } = new();

        private int _reqId = 200;

        public DemoDataService()
        {
            Seed();
        }

        private void Seed()
        {
            Donors.AddRange(new[]
            {
                new Donor{ Id=1, FullName="Ali Hassan", BloodGroup="A+", City="Lahore", Verified=true, Available=true, LastDonationDaysAgo=45, PhoneMasked="03xx-11xxxxx"},
                new Donor{ Id=2, FullName="Sara Khan", BloodGroup="O+", City="Lahore", Verified=true, Available=true, LastDonationDaysAgo=60, PhoneMasked="03xx-22xxxxx"},
                new Donor{ Id=3, FullName="Usman Raza", BloodGroup="B+", City="Karachi", Verified=false, Available=true, LastDonationDaysAgo=25, PhoneMasked="03xx-33xxxxx"},
                new Donor{ Id=4, FullName="Hina Malik", BloodGroup="A+", City="Lahore", Verified=true, Available=false, LastDonationDaysAgo=15, PhoneMasked="03xx-44xxxxx"},
                new Donor{ Id=5, FullName="Zain Ahmed", BloodGroup="AB+", City="Islamabad", Verified=true, Available=true, LastDonationDaysAgo=90, PhoneMasked="03xx-55xxxxx"},
            });

            Requests.AddRange(new[]
            {
                new BloodRequest{ Id=101, PatientName="Umar (Thalassemia)", BloodGroup="A+", City="Lahore", Hospital="Jinnah Hospital", Units=2, Urgency="Emergency", Status="Pending", Notes="Need within 6 hours", CreatedAt=DateTime.Now.AddHours(-2)},
                new BloodRequest{ Id=102, PatientName="Ayesha (Thalassemia)", BloodGroup="O+", City="Lahore", Hospital="Services Hospital", Units=1, Urgency="Regular", Status="Approved", Notes="Scheduled transfusion", CreatedAt=DateTime.Now.AddDays(-1)},
            });
        }

        public IEnumerable<Donor> MatchDonors(string bloodGroup, string city)
        {
            return Donors
                .Where(d => d.BloodGroup == bloodGroup && d.City == city)
                .OrderByDescending(d => d.Verified)
                .ThenByDescending(d => d.Available)
                .ThenByDescending(d => d.LastDonationDaysAgo);
        }

        public BloodRequest CreateRequest(BloodRequest req)
        {
            req.Id = _reqId++;
            req.CreatedAt = DateTime.Now;
            req.Status = "Pending";
            Requests.Insert(0, req);
            return req;
        }

        public void ApproveRequest(int id)
        {
            var r = Requests.FirstOrDefault(x => x.Id == id);
            if (r != null) r.Status = "Approved";
        }

        public void MarkMatched(int id)
        {
            var r = Requests.FirstOrDefault(x => x.Id == id);
            if (r != null) r.Status = "Matched";
        }

        public void ToggleDonorAvailability(int donorId)
        {
            var d = Donors.FirstOrDefault(x => x.Id == donorId);
            if (d != null) d.Available = !d.Available;
        }

        public void VerifyDonor(int donorId, bool verified)
        {
            var d = Donors.FirstOrDefault(x => x.Id == donorId);
            if (d != null) d.Verified = verified;
        }
    }
}
