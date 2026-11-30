using Common.DTOs;
using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Data.DALs;

public sealed class EvaluatorListServerDAL(
    IEvaluatorsDAL evaluators,
    IBadgesDAL badges) : IEvaluatorListDAL
{
    private EvaluatorListDto? cachedDto;

    public async Task<EvaluatorListDto> GetDtoAsync()
    {
        return cachedDto ??= new EvaluatorListDto
        {
            Evaluators = await evaluators.GetAllAsync(),
            Badges = await badges.GetBadgesAsync()
        };
    }

    public Task<List<Evaluator>> GetAllAsync() => evaluators.GetAllAsync();

    public async Task SaveAsync(Evaluator evaluator)
    {
        await evaluators.SaveAsync(evaluator);
        cachedDto = null;
    }

    public async Task DeleteAsync(Guid id)
    {
        await evaluators.DeleteAsync(id);
        cachedDto = null;
    }
}