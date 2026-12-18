
/*
 *  MetaphysicsIndustries.Solus
 *  Copyright (C) 2006-2025 Metaphysics Industries, Inc., Richard Sartor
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
using System.Linq;
using MetaphysicsIndustries.Solus.Exceptions;
using MetaphysicsIndustries.Solus.Sets;

namespace MetaphysicsIndustries.Solus.Functions
{
    public class DivisionOperation : BinaryOperation, IBinaryOperation
    {
        public static readonly DivisionOperation Value = new();

        protected DivisionOperation()
        {
        }

        public override string Name => "/";

        public override OperationPrecedence Precedence
        {
            get { return OperationPrecedence.Division; }
        }

        public override bool IsCommutative
        {
            get { return false; }
        }

        public override ISet GetResultType(SolusEnvironment env,
            IEnumerable<ISet> argTypes)
        {
            var argTypesList = new List<ISet>(argTypes);
            var arg0Type = argTypesList[0];
            var arg1Type = argTypesList[1];
            if (arg0Type.IsSubsetOf(Reals.Value))
            {
                if (arg1Type.IsSubsetOf(Reals.Value))
                    return Reals.Value;
                if (arg1Type.IsSubsetOf(AllVectors.Value))
                    throw new TypeException(
                        "b", "Cannot divide scalar by vector");
                if (arg1Type.IsSubsetOf(AllMatrices.Value))
                {
                    // 1/A == A^-1
                    if (!arg1Type.IsSubsetOf(SquareMatrices.Value))
                        throw new TypeException(
                            "b", "Matrix in the divisor must be square");
                    return arg1Type;
                }
            }
            else if (arg0Type.IsSubsetOf(AllVectors.Value))
            {
                if (arg1Type.IsSubsetOf(Reals.Value))
                    return arg0Type;
                if (arg1Type.IsSubsetOf(AllVectors.Value))
                    throw new TypeException(
                        "b", "Cannot divide vector by vector");
                if (arg1Type.IsSubsetOf(AllMatrices.Value))
                    throw new TypeException(
                        "b", "Cannot divide vector by matrix");
            }
            else if (arg0Type.IsSubsetOf(AllMatrices.Value))
            {
                if (arg1Type.IsSubsetOf(Reals.Value))
                    return arg0Type;
                if (arg1Type.IsSubsetOf(AllVectors.Value))
                    throw new TypeException(
                        "b", "Cannot divide matrix by vector");
                if (arg1Type.IsSubsetOf(AllMatrices.Value))
                {
                    // A/B, B must be square, and A and B must be of compatible size
                    if (!arg1Type.IsSubsetOf(SquareMatrices.Value))
                        throw new TypeException(
                            "b", "Matrix in the divisor must be square");
                    var m0 = (Matrices)arg0Type;
                    var m1 = (Matrices)arg1Type;
                    if (m0.ColumnCount != m1.RowCount)
                        throw new TypeException(
                            "b",
                            "Matrix dimensions do not match for " +
                            "multiplication");
                    return Matrices.Get(m0.RowCount, m1.ColumnCount);
                }
            }

            return Reals.Value;
        }

        public override IFunctionType FunctionType =>
            Sets.Functions.Get(Reals.Value, Reals.Value, Reals.Value);
    }
}
