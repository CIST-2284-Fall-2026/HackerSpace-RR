using Common.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpaceRR.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BadgeViewController(IBadgeViewDAL badges) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<Badge>> GetById(Guid id)
    {
        var badge = await badges.GetByIdAsync(id);
        return badge is null ? NotFound() : Ok(badge);
    }
}
