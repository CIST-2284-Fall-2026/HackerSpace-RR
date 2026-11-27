using Common.Models;

namespace Common.Interfaces;

public interface IEvaluatorsDAL
{
    Task<List<Evaluator>> GetAllAsync();
    Task SaveAsync(Evaluator evaluator);
    Task DeleteAsync(Guid id);
}
