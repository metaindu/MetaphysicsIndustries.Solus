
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

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Solus.Sets;

namespace MetaphysicsIndustries.Solus.Functions
{
    public class ExponentOperation : BinaryOperation, IBinaryOperation
    {
        public static readonly ExponentOperation Value = new ExponentOperation();

        protected ExponentOperation()
        {
        }

        public override string Name => "^";

        public override OperationPrecedence Precedence => OperationPrecedence.Exponent;

        public override ISet GetResultType(SolusEnvironment env,
            IEnumerable<ISet> argTypes)
        {
            var argTypesList = new List<ISet>(argTypes);
            if (argTypesList[0].IsSubsetOf(Reals.Value))
                return Reals.Value;
            if (argTypesList[0].IsSubsetOf(SquareMatrices.Value))
                return SquareMatrices.Value;
            throw new ArgumentException(
                $"Argument wrong type: expected Scala or Matrix but got " +
                $"{argTypesList[0].GetMathType()}");
        }
        public override IFunctionType FunctionType =>
            Sets.Functions.Get(Reals.Value, Reals.Value, Reals.Value);
    }
}
