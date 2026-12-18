using System;
using MetaphysicsIndustries.Solus.Expressions;

namespace MetaphysicsIndustries.Solus.Exceptions;

/// <summary>
/// Indicates that an expression or sub-expression is not well-defined.
/// </summary>
public class IllDefinedException : SolusException
{
    public readonly Expression Expression;
    public IllDefinedException(Expression expr, string message)
        : base(message)
    {
        Expression = expr;
    }
}