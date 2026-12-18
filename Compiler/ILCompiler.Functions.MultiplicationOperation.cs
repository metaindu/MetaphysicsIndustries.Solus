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
using MetaphysicsIndustries.Solus.Compiler.IlExpressions;
using MetaphysicsIndustries.Solus.Expressions;
using MetaphysicsIndustries.Solus.Functions;
using MetaphysicsIndustries.Solus.Sets;

namespace MetaphysicsIndustries.Solus.Compiler
{
    public partial class ILCompiler
    {
        public IlExpression ConvertToIlExpression(
            MultiplicationOperation func, NascentMethod nm,
            SolusEnvironment env, VariableIdentityMap variables,
            List<Expression> arguments)
        {
            // this works for multiplying scalars with each other
            IlExpression expr;
            expr = ConvertToIlExpression(arguments[0], nm, env, variables);
            int i;
            for (i = 1; i < arguments.Count; i++)
                expr = new MulIlExpression(
                    expr,
                    ConvertToIlExpression(arguments[i], nm, env, variables));

            var argsByRank =
                MultiplicationOperation.GroupArgumentsByTensorRank(
                    arguments, env);

            // Theoretically, we could multiply a column vector times a row
            // vector, but we don't have that distinction supported at this
            // time, so just bail if there's more than one vector.
            if (argsByRank[1].Count > 1)
                throw new InvalidOperationException(
                    "Multiplying more than one vector is not supported");

            // convert rank 0 scalars to plain ldc instructions
            // convert rank 1 vectors to 1-d array objects
            // convert rank 2 matrices to 2-d array objects
            //
            // from MultiplicationOperation.GetResultType:
            //
            //     ss+ -> scalar
            //     s+m+s -> matrix with scalar
            //     s+vs+ -> vector with scalar
            //     s*vs*vs* -> error, unless row*column
            //     s*vs*v(s*v)+s* -> error
            //     (s*m)+s* -> matmult, possibly w/scalar
            //     (s*m)+s*vs* s*v(s*m)+s* -> matvec, possibly w/scalar
            //
            //     generally, all scalars can be shifted to the left
            //     if there's more than one vector anywhere, probably an error
            //     if there are more than two vectors, error
            //     vectors and matrices must remain in order
            //
            // what about m*v*m ? left-to-right?

            // multiply scalars
            expr = ConvertToIlExpression(argsByRank[0][0], nm, env, variables);
            // int i;
            for (i = 1; i < argsByRank[0].Count; i++)
                expr = new MulIlExpression(
                    expr,
                    ConvertToIlExpression(argsByRank[0][i], nm, env,
                        variables));

            // multiply previous scalar result (if any) with vector

            // if more than one vector, then balk

            // if no vector, multiply previous scalar result (if any) with initial matrix

            // multiply matrices together
            //
            // try to do full inline, because that would be very fast.
            //
            // see about estimating the maximum matrix sizes we could inline
            // with a 64kb limit on function size. COUNTERPOINT: this mul
            // operation is potentially only _part_ of a larger expression,
            // and we have no idea as of yet how much the rest of the
            // expression will use up. Maybe keep a running tally? Ah, but
            // that's an optimization for a future date. For now, just be
            // naive.
            //
            // c_ij = Sigma(a_ik * b_kj)

            Expression a = null;
            if (argsByRank[2].Count > 0)
            {
                a = argsByRank[2][0];
                expr = ConvertToIlExpression(a, nm, env, variables);
            }
            for (i = 1; i < argsByRank[2].Count; i++)
            {
                var b = argsByRank[2][i];
                var am = (Matrices)a.GetResultType(env);
                var bm = (Matrices)b.GetResultType(env);
                var m = am.RowCount;
                var n = am.ColumnCount;
                var p = bm.ColumnCount;
                var f = MatrixMultPrebuilts.Get(m, n, p);

                // allocate the float[m,p] array for c
                var arrayType = typeof(float[,]);
                var ctor = arrayType.GetConstructor(
                    [typeof(int), typeof(int)]);
                var c = new NewObjIlExpression(ctor,
                    new LoadConstantIlExpression(m),
                    new LoadConstantIlExpression(p));

                expr = new CallIlExpression(f,
                    expr,
                    ConvertToIlExpression(b, nm, env, variables),
                    c);
            }

            // multiply previous vector (if any) with matrix results
            //
            // again: what about m*v*m?
            // for now: just fail or something

            return expr;
        }
    }
}