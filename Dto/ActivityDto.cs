namespace angularSPA.Dto
{
    public record ActivityDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
    }
}
