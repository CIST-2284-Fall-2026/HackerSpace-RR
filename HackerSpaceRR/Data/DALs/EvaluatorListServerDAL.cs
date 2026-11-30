using Common.DTOs;
using Common.Interfaces;
using Common.Models;

namespace HackerSpaceRR.Data.DALs;

public sealed class EvaluatorListServerDAL(IEvaluatorsDAL evaluators, IBadgesDAL badges) : IEvaluatorListDAL
{
    public async Task<EvaluatorListDto> GetDtoAsync() => new()
    {
        Evaluators = await evaluators.GetAllAsync(),
        Badges = await badges.GetBadgesAsync()
    };

    public Task<List<Evaluator>> GetAllAsync() => evaluators.GetAllAsync();
    public Task SaveAsync(Evaluator evaluator) => evaluators.SaveAsync(evaluator);
    public Task DeleteAsync(Guid id) => evaluators.DeleteAsync(id);
}
