namespace MantuAPi.Model
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public decimal Salary { get; set; }
        public string? PhotoUrl { get; set; }
        public string Language { get; set; }
        public string Department { get; set; }
        public int LocationID { get; set; }
        public string LocationName { get; set; }
        public List<int> HabitIds { get; set; } = new List<int>();
        public List<string> HabitNames { get; set; } = new List<string>();  // optional
    }
}