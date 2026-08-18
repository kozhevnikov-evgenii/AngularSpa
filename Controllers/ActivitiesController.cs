using angularSPA.Dto;
using AngularSPA.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace angularSPA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivitiesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ICollection<ActivityDto>>> GetAll(CancellationToken ct)
    {
        var activities = await context.Activities
            .Select(x => new ActivityDto()
            {
                Id = x.Id,
                Name = x.Name
            })
            .ToListAsync(ct);

        return Ok(activities);
    }
}