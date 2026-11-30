using Common.Models;

namespace Common.DTOs;

public sealed class BadgeEditDto
{
    public Badge Badge { get; set; } = new();
    public List<Evaluator> Evaluators { get; set; } = [];
}
