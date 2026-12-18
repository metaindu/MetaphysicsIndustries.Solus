using System;
using MetaphysicsIndustries.Solus.Expressions;

namespace MetaphysicsIndustries.Solus.Exceptions;

/// <summary>
/// Indicates that an expression or sub-expression is not well-formed.
/// </summary>
public class IllFormedException : SolusException
{
    public readonly Expression Expression;
    public IllFormedException(Expression expr, string message)
        : base(message)
    {
        Expression = expr;
    }
}