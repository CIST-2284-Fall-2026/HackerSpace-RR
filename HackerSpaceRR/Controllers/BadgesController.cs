using Common.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpaceRR.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BadgesController(IBadgesDAL badges) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<Badge>>> GetAll() => Ok(await badges.GetBadgesAsync());

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<Badge>> GetById(Guid id)
    {
        var badge = await badges.GetBadgeByIdAsync(id);
        if (badge is null)
            return NotFound();

        if (!User.IsInRole("Admin") && !User.IsInRole("Editors"))
            badge.Evaluators.Clear();

        return Ok(badge);
    }

    [HttpPost]
    [Authorize(Roles = "Admin, Editors")]
    public async Task<IActionResult> Add(Badge badge)
    {
        badge.Id = Guid.Empty;
        await badges.AddBadgeAsync(badge);
        return CreatedAtAction(nameof(GetById), new { id = badge.Id }, badge);
    }

    [HttpPut]
    [Authorize(Roles = "Admin, Editors")]
    public async Task<IActionResult> Update(Badge badge)
    {
        try
        {
            await badges.UpdateBadgeAsync(badge);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin, Editors")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await badges.DeleteBadgeAsync(id);
        return NoContent();
    }
}
