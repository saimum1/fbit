namespace garmentsiq.Dto
{
    public class UserDto
    {
        public int Id { get; set; }
        
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Role { get; set; }
        public string? Unit { get; set; }

        public int? TechnicianId { get; set; }
    }
}