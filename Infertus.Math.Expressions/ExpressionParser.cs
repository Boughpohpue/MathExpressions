using Infertus.Math.Expressions.Extensions;
using Infertus.Math.Expressions.Models;

namespace Infertus.Math.Expressions;

public static class ExpressionParser
{
    public static ParsedExpression Parse(string expression)
    {
        var parsed = new ParsedExpression(expression);

        if (!expression.IsValidExpression())
            return parsed;

        var startIndex = 0;
        var endIndex = expression.Length - 1;

        if (expression.HasWrappingBrackets())
        {
            startIndex++;
            endIndex--;
        }

        int depth = 0;
        var curExpr = string.Empty;
        for (int i = startIndex; i <= endIndex; i++)
        {
            char c = expression[i];
            if (depth == 0 && curExpr.Length > 0 
                && CharExtensions.IsOperationChar(c))
            {
                parsed.Operations.Add(c);
                parsed.Expressions.Add(curExpr);
                curExpr = string.Empty;
            }
            else
            {
                curExpr += c;
                if (c == '(') depth++;
                else if (c == ')') depth--;
            }
        }

        if (!string.IsNullOrEmpty(curExpr))
            parsed.Expressions.Add(curExpr);

        return parsed;
    }
}
