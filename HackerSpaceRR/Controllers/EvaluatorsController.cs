using Common.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpaceRR.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin, Editors, Evaluators")]
public sealed class EvaluatorsController(IEvaluatorsDAL evaluators) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Evaluator>>> GetAll() => Ok(await evaluators.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Evaluator>> GetById(Guid id)
    {
        var evaluator = (await evaluators.GetAllAsync()).Find(item => item.Id == id);
        return evaluator is null ? NotFound() : Ok(evaluator);
    }

    [HttpPost]
    [Authorize(Roles = "Admin, Editors")]
    public async Task<IActionResult> Add(Evaluator evaluator)
    {
        evaluator.Id = Guid.Empty;
        await evaluators.SaveAsync(evaluator);
        return NoContent();
    }

    [HttpPut]
    [Authorize(Roles = "Admin, Editors")]
    public async Task<IActionResult> Update(Evaluator evaluator)
    {
        if (evaluator.Id == Guid.Empty)
            return BadRequest();

        if (!(await evaluators.GetAllAsync()).Exists(item => item.Id == evaluator.Id))
            return NotFound();

        await evaluators.SaveAsync(evaluator);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin, Editors")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await evaluators.DeleteAsync(id);
        return NoContent();
    }
}
