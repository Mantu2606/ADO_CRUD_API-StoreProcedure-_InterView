using Microsoft.OpenApi.Writers;

namespace MantuAPi.Model
{
    public class User
    {
        public int UserId { get; set; }       // ✅ renamed id → UserId
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public decimal Salary { get; set; }
        public string? PhotoUrl { get; set; }
        public string Language { get; set; }   // ✅ fixed typo
        public string Department { get; set; }
        public int LocationID { get; set; }  // FK to Location
        public List<int> HabbitIds { get; set; }   // multiple habits
    }
}