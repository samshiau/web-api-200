using Marten;
using Marten.Internal.CodeGeneration;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Vip.Api.VIPs;

[ApiController]
public class VIPsAccessController: ControllerBase
{
    [HttpPost("/vips")]
    public async Task<ActionResult> AddVIPAsync(
        [FromBody] CreateVIPrequest request,
        [FromServices] TimeProvider clock,
        [FromServices] IDocumentSession session,
        CancellationToken token
        )
    {
        var response = new CreateVIPrequest
        {
            VIPId = Guid.NewGuid(), // Maybe slime? has to be the database id?
            Description = request.Description,
            ReportedAt = clock.GetLocalNow(), // Slime. Fake - this has to come from authorization.
            Sub = request.Sub,
        };
        var entity = response.MapToEntity();
        session.Store(entity);
        await session.SaveChangesAsync();
        return Created($"/employee/problems/{response.VIPId}", response);
    }

    [HttpGet("/vips/{VIPId:guid}")]
    public async Task<ActionResult> GetVIPByIdAsync(
        Guid VIPId,
        [FromServices] IDocumentSession session,
        CancellationToken token) 
    {
        var entity = await session.Query<VIPEntity>().SingleOrDefaultAsync(p => p.Id == VIPId);

        if (entity is null)
        {
            return NotFound();
        }
        else
        {
            var response = entity.MapToResponse();
            return Ok(response);
        }
    }
}

public record CreateVIPrequest
{
    public Guid VIPId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Sub { get; set; } = string.Empty;
    public DateTimeOffset ReportedAt{ get; set; }

    public VIPEntity MapToEntity() {
        return new VIPEntity
        {
            Id = VIPId,
            Sub = Sub,
            ReportedAt = ReportedAt,
            Description = Description,
        };

    }

}

public class VIPEntity
{
    public Guid Id { get; set; }
    

    public DateTimeOffset ReportedAt { get; set; }

    public string Sub { get; set; }= string.Empty;
    
    public string Description { get; set; } = string.Empty;

    public CreateVIPrequest MapToResponse()
    {
        return new CreateVIPrequest
        {
            VIPId = Id,
            Sub = Sub,
            ReportedAt = ReportedAt,
            Description = Description,
        };
    }
}

public record GetVIPrequest { 

}
