using System.Collections.Concurrent;
using Common.Interfaces;
using Common.Models;

namespace Common.DAL;

public sealed class EvaluatorsDALMock : IEvaluatorsDAL
{
    private readonly ConcurrentDictionary<Guid, Evaluator> evaluators = new();

    public Task<List<Evaluator>> GetAllAsync() =>
        Task.FromResult(evaluators.Values.OrderBy(person => person.Name).Select(person => person with { }).ToList());

    public Task SaveAsync(Evaluator evaluator)
    {
        if (evaluator.Id == Guid.Empty)
        {
            var id = Guid.NewGuid();
            evaluators.TryAdd(id, evaluator with { Id = id });
        }
        else if (evaluators.TryGetValue(evaluator.Id, out var current))
        {
            evaluators.TryUpdate(evaluator.Id, evaluator with { }, current);
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        evaluators.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}
