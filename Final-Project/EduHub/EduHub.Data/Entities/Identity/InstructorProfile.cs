namespace EduHub.Data.Entities.Identity
{
    public class InstructorProfile
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? ProfilePictureUrl { get; set; }

        public string? Bio { get; set; }

        public string? Expertise { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}