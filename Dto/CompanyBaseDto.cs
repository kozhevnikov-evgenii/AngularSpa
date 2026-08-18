namespace angularSPA.Dto
{
    public record CompanyBaseDto
    {
        public required string Name { get; set; }
        public required Guid ActivityId { get; set; }
        public required string ActivityName { get; set; }
    }
}
