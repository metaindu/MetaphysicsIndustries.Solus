using System.Collections.Generic;
using MetaphysicsIndustries.Solus.Sets;

namespace MetaphysicsIndustries.Solus.Functions;

/// <summary>
/// Create a sequence of objects
/// </summary>
public class SeqFunction : Function
{
    public static readonly SeqFunction Value = new SeqFunction();

    protected SeqFunction()
    {
    }

    public override string Name => "seq";
    public override string DocString => "Create a sequence of objects";
    private readonly List<Parameter> _parameters = new()
    {
        new("a", MathObjects.Value)
    };

    public override IReadOnlyList<Parameter> Parameters => _parameters;
    public override bool IsVariadic => true;
    public override ISet VariadicParameterType => MathObjects.Value;

    public override ISet GetResultType(SolusEnvironment env,
        IEnumerable<ISet> argTypes)
    {
        return Sequences.Value;
    }

    public override IFunctionType FunctionType =>
        VariadicFunctions.Get(Sequences.Value, MathObjects.Value);
}