using Common.DTOs;
using Common.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpaceRR.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin, Editors")]
public sealed class BadgeEditController(IBadgeEditDAL badges) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BadgeEditDto>> GetById(Guid id)
    {
        var dto = await badges.GetBadgeEditDtoAsync(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Badge badge)
    {
        badge.Id = Guid.Empty;
        await badges.AddAsync(badge);
        return CreatedAtAction(nameof(GetById), new { id = badge.Id }, null);
    }

    [HttpPut]
    public async Task<IActionResult> Update(Badge badge)
    {
        try
        {
            await badges.UpdateAsync(badge);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
