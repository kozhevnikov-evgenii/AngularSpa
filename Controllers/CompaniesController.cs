using angularSPA.Dto;
using AngularSPA.Data;
using AngularSPA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AngularSPA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompaniesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ICollection<CompanyDto>>> GetAll(CancellationToken ct)
    {
        var companies = await context.Companies
            .Include(x => x.Activity)
            .Select(x => new CompanyDto()
            {
                ActivityId = x.ActivityId,
                ActivityName = x.Activity.Name,
                Name = x.Name,
                Id = x.Id
            })
            .ToListAsync(ct);
        return Ok(companies);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateCompanyDto dto, CancellationToken ct)
    {
        var activity = await context
            .Activities
            .FirstOrDefaultAsync(x => x.Id == dto.ActivityId, ct);

        if (activity is null)
            return BadRequest("Activity not exist");

        var company = new Company()
        {
            Name = dto.Name,
            ActivityId = dto.ActivityId
        };

        await context.AddAsync(company, ct);
        await context.SaveChangesAsync(ct);

        return company.Id;
    }

    [HttpDelete("{companyId}")]
    public async Task<ActionResult> Delete(Guid companyId, CancellationToken ct)
    {
        var company = await context.Companies.FirstOrDefaultAsync(x => x.Id == companyId, ct);

        if (company is null)
            return BadRequest("Company not found");

        context.Companies.Remove(company);

        await context.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpPut]
    public async Task<ActionResult> Edit([FromBody] EditCompanyDto dto, CancellationToken ct)
    {
        var company = await context.Companies.FirstOrDefaultAsync(x => x.Id == dto.Id, ct);

        if (company is null)
            return BadRequest("Company not found");

        var activity = await context
            .Activities
            .FirstOrDefaultAsync(x => x.Id == dto.ActivityId, ct);

        if (activity is null)
            return BadRequest("Activity not exist");

        company.Name = dto.Name;
        company.ActivityId = dto.ActivityId;

        await context.SaveChangesAsync(ct);

        return NoContent();
    }
}
