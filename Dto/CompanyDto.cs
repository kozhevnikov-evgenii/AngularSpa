namespace angularSPA.Dto
{
    public record CompanyDto : CompanyBaseDto
    {
        public Guid Id { get; set; }
    }
}
