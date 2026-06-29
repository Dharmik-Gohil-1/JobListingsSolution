namespace JobListings.Application.DTOs.Responses
{
    public class JobDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string EmploymentType { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
