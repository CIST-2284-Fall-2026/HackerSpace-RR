using Common.Models;

namespace Common.DTOs;

public sealed class EvaluatorListDto
{
    public List<Evaluator> Evaluators { get; set; } = [];
    public List<Badge> Badges { get; set; } = [];
}
