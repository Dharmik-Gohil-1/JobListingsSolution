namespace JobListings.Application.DTOs.Requests
{
    public class JobFilterDto
    {
        public string? Location { get; set; }
        public string? EmploymentType { get; set; }
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; } // "PublishedDateDesc", "PublishedDateAsc"
        public bool? IsActive { get; set; } = true;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
