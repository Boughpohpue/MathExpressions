using Infertus.Math.Expressions.Enums;
using Infertus.Math.Expressions.Extensions;

namespace Infertus.Math.Expressions.Models;

public class CompilationContext
{
    public List<Operation> Operations { get; init; }
    public List<Expression> Expressions { get; init; }
    public Stack<Operation> OperationsStack { get; init; }
    public Stack<Expression> ExpressionsStack { get; init; }

    public CompilationContext(ExpressionChain container)
    {
        Operations = new List<Operation>();
        Expressions = new List<Expression>();
        OperationsStack = new Stack<Operation>(container.Operations.Reverted());
        ExpressionsStack = new Stack<Expression>(container.Expressions.Reverted());
    }

    public ExpressionChain ToExpressionChain()
    {
        while (OperationsStack.Count > 0) Operations.Add(OperationsStack.Pop());
        while (ExpressionsStack.Count > 0) Expressions.Add(ExpressionsStack.Pop());
        return new ExpressionChain(Operations, Expressions);
    }
}
