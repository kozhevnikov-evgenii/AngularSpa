namespace angularSPA.Dto
{
    public record EditCompanyDto : CreateCompanyDto
    {
        public Guid Id { get; set; }
    }
}
