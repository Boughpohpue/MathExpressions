using Infertus.Math.Expressions.Enums;
using Infertus.Math.Expressions.Extensions;
using Infertus.Math.Expressions.Models;

namespace Infertus.Math.Expressions;

public static class MathExpressionCompiler
{
    public static ExpressionChain Compile(ExpressionChain chain)
    {
        var ctx = new CompilationContext(chain);
        var compiledExpressionAdded = false;
        while (ctx.OperationsStack.Count > 0)
        {
            var op = ctx.OperationsStack.Pop();
            if (op.GetPriority() >= OperationPriority.Multiplicative
                && ctx.ExpressionsStack.Count > 1
                && !compiledExpressionAdded)
            {
                ctx.Expressions.Add(new Expression(ctx.ExpressionsStack.Pop(), ctx.ExpressionsStack.Pop(), op));
                compiledExpressionAdded = true;
            }
            else
            {
                ctx.Operations.Add(op);
                ctx.Expressions.Add(ctx.ExpressionsStack.Pop());
                compiledExpressionAdded = false;
            }
        }

        return ctx.ToExpressionChain().GetCompiled();
    }
}
