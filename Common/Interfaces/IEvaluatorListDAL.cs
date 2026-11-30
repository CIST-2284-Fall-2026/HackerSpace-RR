using Common.DTOs;

namespace Common.Interfaces;

public interface IEvaluatorListDAL : IEvaluatorsDAL
{
    Task<EvaluatorListDto> GetDtoAsync();
}
