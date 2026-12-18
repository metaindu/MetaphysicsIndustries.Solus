
/*
 *  MetaphysicsIndustries.Solus
 *  Copyright (C) 2006-2022 Metaphysics Industries, Inc., Richard Sartor
 *
 *  This library is free software; you can redistribute it and/or
 *  modify it under the terms of the GNU Lesser General Public
 *  License as published by the Free Software Foundation; either
 *  version 3 of the License, or (at your option) any later version.
 *
 *  This library is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU
 *  Lesser General Public License for more details.
 *
 *  You should have received a copy of the GNU Lesser General Public
 *  License along with this library; if not, write to the Free Software
 *  Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301
 *  USA
 *
 */

using System.Collections.Generic;
using System.Linq;
using MetaphysicsIndustries.Solus.Sets;

namespace MetaphysicsIndustries.Solus.Functions;

/// <summary>
/// Determinant of a square matrix
/// </summary>
public class DeterminantFunction : Function
{
    public static readonly DeterminantFunction Value = new();

    public override string Name => "det";
    public override string DocString => "Calculate the determinant of a matrix";


    public override IReadOnlyList<Parameter> Parameters { get; } =
        new[] { new Parameter("arg", SquareMatrices.Value) };
    public override ISet GetResultType(SolusEnvironment env,
        IEnumerable<ISet> argTypes)
    {
        return Reals.Value;
    }

    public override IFunctionType FunctionType =>
        Sets.Functions.Get(Reals.Value, SquareMatrices.Value);
}