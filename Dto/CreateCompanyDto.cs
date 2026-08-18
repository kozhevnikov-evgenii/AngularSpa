namespace angularSPA.Dto
{
    public record CreateCompanyDto
    {
        public required string Name { get; set; }
        public required Guid ActivityId { get; set; }
    }
}
