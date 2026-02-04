using Infertus.Math.Expressions.Enums;
using Infertus.Math.Expressions.Extensions;

namespace Infertus.Math.Expressions.Models;

public class ExpressionChain
{
    public List<Operation> Operations { get; init; }
    public List<Expression> Expressions { get; init; }

    public ExpressionChain(List<Operation> ops, List<Expression> exprs)
    {
        Operations = ops;
        Expressions = exprs;

        var s = $"{this}";
        if (s.Count('(') > 1)
            CalculationLog.Add($"{this}");
    }

    public string ExpressionString => GetExpressionString();

    public bool CanSkipCompilation => 
        Operations.Count == 1 || Operations.Count(o => o.GetPriority() >= OperationPriority.Multiplicative) == 0;

    public ExpressionChain GetCompiled() =>
        CanSkipCompilation
            ? this
            : MathExpressionCompiler.Compile(this);

    public override string ToString() =>
        $"({GetExpressionString()})";

    private string GetExpressionString()
    {
        var s = $"{Expressions[0].CleanExpression}";
        for (var i = 0; i < Operations.Count; i++)
            s += $"{(char)Operations[i]}{Expressions[i + 1].CleanExpression}";
        return s;
    }
}
