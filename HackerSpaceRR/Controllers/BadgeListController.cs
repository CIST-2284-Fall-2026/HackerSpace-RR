using Common.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpaceRR.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BadgeListController(IBadgeListDAL badges) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<Badge>>> GetAll() => Ok(await badges.GetAllAsync());

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin, Editors")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await badges.DeleteAsync(id);
        return NoContent();
    }
}
