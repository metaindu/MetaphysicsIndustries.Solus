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
using System.Text;
using MetaphysicsIndustries.Solus.Exceptions;
using MetaphysicsIndustries.Solus.Expressions;
using MetaphysicsIndustries.Solus.Functions;
using MetaphysicsIndustries.Solus.Sets;
using MetaphysicsIndustries.Solus.Transformers;
using MetaphysicsIndustries.Solus.Values;

namespace MetaphysicsIndustries.Solus.Evaluators
{
    public partial class BasicEvaluator
    {
        public IMathObject CallFunction(AbsoluteValueFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            return Math.Abs(args[0].ToNumber().Value).ToNumber();
        }

        public IMathObject CallFunction(AdditionOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            // TODO: vector
            // TODO: matrix
            // TODO: string?
            var type = args[0].GetMathType();
            if (type == Reals.Value)
            {
                float sum = 0;
                foreach (var arg in args)
                {
                    sum += arg.ToNumber().Value;
                }

                return sum.ToNumber();
            }

            if (type is Vectors vs)
            {
                var N = vs.Dimension;
                int i, j;
                var result = new float[N];
                for (j = 0; j < N; j++)
                    result[j] = 0;
                for (i = 0; i < args.Length; i++)
                {
                    var arg = args[i].ToVector();
                    for (j = 0; j < N; j++)
                        result[j] += arg[j].ToNumber().Value;
                }

                return result.ToVector();
            }

            if (type is Matrices ms)
            {
                var R = ms.RowCount;
                var C = ms.ColumnCount;
                int i, r, c;
                var result = new float[R, C];
                for (r = 0; r < R; r++)
                for (c = 0; c < C; c++)
                    result[r, c] = 0;
                for (i = 0; i < args.Length; i++)
                {
                    var arg = args[i].ToMatrix();
                    for (r = 0; r < R; r++)
                    for (c = 0; c < C; c++)
                        result[r, c] += arg[r, c].ToNumber().Value;
                }

                return result.ToMatrix();
            }

            throw new TypeException(
                $"Type not supported: {type.DisplayName}");
        }

        public IMathObject CallFunction(ArccosecantFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            return
                ((float)Math.Asin(1 / args[0].ToNumber().Value)).ToNumber();
        }

        public IMathObject CallFunction(ArccosineFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            var arg0 = args[0].ToNumber().Value;
            if (arg0 < -1)
                throw new OperandException(
                    "Argument less than -1");
            if (arg0 > 1)
                throw new OperandException(
                    "Argument greater than 1");
            return ((float)Math.Acos(arg0)).ToNumber();
        }

        public IMathObject CallFunction(ArccotangentFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            var x = args[0].ToNumber().Value;
            return ((float)(Math.Atan2(1, x))).ToNumber();
        }

        public IMathObject CallFunction(ArcsecantFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            return ((float)Math.Acos(1 / args[0].ToNumber().Value)).ToNumber();
        }

        public IMathObject CallFunction(ArcsineFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            var arg0 = args[0].ToNumber().Value;
            if (arg0 < -1)
                throw new OperandException(
                    "Argument less than -1");
            if (arg0 > 1)
                throw new OperandException(
                    "Argument greater than 1");
            return ((float)Math.Asin(arg0)).ToNumber();
        }

        public IMathObject CallFunction(Arctangent2Function f,
            IMathObject[] args, SolusEnvironment env)
        {
            return ((float)Math.Atan2(args[0].ToNumber().Value,
                args[1].ToNumber().Value)).ToNumber();
        }

        public IMathObject CallFunction(ArctangentFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            return ((float)Math.Atan(args[0].ToNumber().Value)).ToNumber();
        }

        public IMathObject CallFunction(BitwiseAndOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            // TODO: BitwiseAndOperation is a BinaryOperation, but
            //       BitwiseOrOperation is an AssociativeCommutativeOperation.
            //       probably make this work on more than two arguments.
            return new Number((long)args[0].ToNumber().Value &
                              (long)args[1].ToNumber().Value);
        }

        public IMathObject CallFunction(BitwiseOrOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            long value = 0;

            foreach (var arg in args)
            {
                value |= (long)arg.ToNumber().Value;
            }

            return value.ToNumber();
        }

        public IMathObject CallFunction(CeilingFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            return ((float)Math.Ceiling(args[0].ToNumber().Value)).ToNumber();
        }

        public IMathObject CallFunction(ConcatFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            var sb = new StringBuilder();
            foreach (var arg in args)
                sb.Append(arg.ToStringValue().Value);
            return new StringValue(sb.ToString());
        }

        public IMathObject CallFunction(CosecantFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            return
                ((float)(1 / Math.Sin(args[0].ToNumber().Value))).ToNumber();
        }

        public IMathObject CallFunction(CosineFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            return ((float)Math.Cos(args[0].ToNumber().Value)).ToNumber();
        }

        public IMathObject CallFunction(CotangentFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            return
                ((float)(1 / Math.Tan(args[0].ToNumber().Value))).ToNumber();
        }

        public IMathObject CallFunction(DeriveOperator f, IMathObject[] args,
            SolusEnvironment env)
        {
            var derive = new DerivativeTransformer();
            var expr = (Expression)args[0];
            var v = ((VariableAccess)args[1]).VariableName;
            return derive.Transform(expr, new VariableTransformArgs(v));
        }

        public IMathObject CallFunction(DeterminantFunction ff, IMathObject[] args,
            SolusEnvironment env)
        {
            var m = args[0].ToMatrix();
            int rr = m.RowCount;
            int cc = m.ColumnCount;
            if (rr < 1)
                throw new ArgumentException(
                    "Matrix must have positive dimensions");
            if (rr != cc)
                throw new ArgumentException(
                    "Argument must be a square matrix");
            if (rr == 1)
                return m[0, 0];
            if (rr == 2)
            {
                var a = m[0, 0].ToNumber().Value;
                var b = m[0, 1].ToNumber().Value;
                var c = m[1, 0].ToNumber().Value;
                var d = m[1, 1].ToNumber().Value;
                return new Number(a * d - b * c);
            }

            if (rr == 3)
            {
                var a = m[0, 0].ToNumber().Value;
                var b = m[0, 1].ToNumber().Value;
                var c = m[0, 2].ToNumber().Value;
                var d = m[1, 0].ToNumber().Value;
                var e = m[1, 1].ToNumber().Value;
                var f = m[1, 2].ToNumber().Value;
                var g = m[2, 0].ToNumber().Value;
                var h = m[2, 1].ToNumber().Value;
                var i = m[2, 2].ToNumber().Value;
                return new Number(a * e * i + b * f * g + c * d * h
                                   - c * e * g - b * d * i - a * f * h);
            }

            if (rr == 4)
            {
                var m00 = m[0, 0].ToNumber().Value;
                var m01 = m[0, 1].ToNumber().Value;
                var m02 = m[0, 2].ToNumber().Value;
                var m03 = m[0, 3].ToNumber().Value;
                var m10 = m[0, 0].ToNumber().Value;
                var m11 = m[1, 1].ToNumber().Value;
                var m12 = m[1, 2].ToNumber().Value;
                var m13 = m[1, 3].ToNumber().Value;
                var m20 = m[2, 0].ToNumber().Value;
                var m21 = m[2, 1].ToNumber().Value;
                var m22 = m[2, 2].ToNumber().Value;
                var m23 = m[2, 3].ToNumber().Value;
                var m30 = m[3, 0].ToNumber().Value;
                var m31 = m[3, 1].ToNumber().Value;
                var m32 = m[3, 2].ToNumber().Value;
                var m33 = m[3, 3].ToNumber().Value;
                return new Number(
                    m03 * m12 * m21 * m30 - m02 * m13 * m21 * m30 -
                    m03 * m11 * m22 * m30 + m01 * m13 * m22 * m30 +
                    m02 * m11 * m23 * m30 - m01 * m12 * m23 * m30 -
                    m03 * m12 * m20 * m31 + m02 * m13 * m20 * m31 +
                    m03 * m10 * m22 * m31 - m00 * m13 * m22 * m31 -
                    m02 * m10 * m23 * m31 + m00 * m12 * m23 * m31 +
                    m03 * m11 * m20 * m32 - m01 * m13 * m20 * m32 -
                    m03 * m10 * m21 * m32 + m00 * m13 * m21 * m32 +
                    m01 * m10 * m23 * m32 - m00 * m11 * m23 * m32 -
                    m02 * m11 * m20 * m33 + m01 * m12 * m20 * m33 +
                    m02 * m10 * m21 * m33 - m00 * m12 * m21 * m33 -
                    m01 * m10 * m22 * m33 + m00 * m11 * m22 * m33);
            }

            throw new NotImplementedException();
        }


        public IMathObject CallFunction(DistFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            var arg0 = args[0].ToNumber().Value;
            var arg1 = args[1].ToNumber().Value;
            return ((float)Math.Sqrt(arg0 * arg0 + arg1 * arg1)).ToNumber();
        }

        public IMathObject CallFunction(DistSqFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            var arg0 = args[0].ToNumber().Value;
            var arg1 = args[1].ToNumber().Value;
            return (arg0 * arg0 + arg1 * arg1).ToNumber();
        }

        public IMathObject CallFunction(DivisionOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            var arg0 = args[0];
            var arg1 = args[1];

            ISet getType(IMathObject arg, string paramName)
            {
                if (Reals.Value.Contains(arg)) return Reals.Value;
                if (AllVectors.Value.Contains(arg)) return AllVectors.Value;
                if (AllMatrices.Value.Contains(arg)) return AllMatrices.Value;
                throw new ArgumentException(
                    $"Argument \"{paramName}\": " +
                    $"unsupported type: {arg.GetMathType()}");
            }

            var arg0Type = getType(arg0, f.Parameters[0].Name);
            var arg1Type = getType(arg1, f.Parameters[1].Name);

            Expression expr;
            IMatrix m2;
            IMathObject mo;

            if (arg0Type == Reals.Value)
            {
                if (arg1Type == Reals.Value)
                {
                    var y = args[1].ToNumber().Value;
                    if (y == 0)
                        throw new OperandException("Division by zero");
                    var x = args[0].ToNumber().Value;
                    return (x / y).ToNumber();
                }

                if (arg1Type == AllVectors.Value)
                    throw new ArgumentException(
                        "Cannot divide scalar by vector");

                // arg1Type == AllMatrices.Value
                // check square matrix
                if (!SquareMatrices.Value.Contains(arg1))
                    throw new ArgumentException(
                        "Matrix in divisor must be square");
                // invert
                mo = CallFunction(
                    MatrixInverseFunction.Value, new[] { arg1 }, env);
                m2 = mo.ToMatrix();
                // multiply by scalar (maybe pass to MultiplicationOperation
                mo = CallFunction(
                    MultiplicationOperation.Value, new[] { arg0, m2 }, env);
                return mo;
            }

            if (arg0Type == AllVectors.Value)
            {
                var v = arg0.ToVector();
                if (arg1Type == Reals.Value)
                {
                    var y = args[1].ToNumber().Value;
                    if (y == 0)
                        throw new OperandException("Division by zero");
                    var values=new float[v.Length];
                    v.FillArray(values);
                    for (int i = 0; i < v.Length; i++)
                        values[i] /= y;

                    return Vector.FromComponents(values);
                }

                if (arg1Type == AllVectors.Value)
                    throw new ArgumentException(
                        "Cannot divide vector by vector");
                throw new ArgumentException("Cannot divide matrix by vector");
            }

            // arg0Type == AllMatrices.Value
            var m = arg0.ToMatrix();
            if (arg1Type == Reals.Value)
            {
                var y = args[1].ToNumber().Value;
                if (y == 0)
                    throw new OperandException("Division by zero");
                var values=new float[m.RowCount,m.ColumnCount];
                m.FillArray(values);
                int r, c;
                for (r=0;r<m.RowCount;r++)
                for (c = 0; c < m.ColumnCount; c++)
                    values[r, c] /= y;

                return new Matrix(values);
            }

            if (arg1Type == AllVectors.Value)
                throw new ArgumentException(
                    "Cannot divide matrix by vector");

            // arg1Type == AllMatrices.Value
            // check square matrix
            if (!SquareMatrices.Value.Contains(arg1))
                throw new ArgumentException(
                    "Matrix in divisor must be square");
            // invert
            mo = CallFunction(
                MatrixInverseFunction.Value, new[] { arg1 }, env);
            m2 = mo.ToMatrix();
            // multiply by scalar (maybe pass to MultiplicationOperation
            mo = CallFunction(
                MultiplicationOperation.Value, new[] { arg0, m2 }, env);
            return mo;
        }

        public IMathObject CallFunction(EqualComparisonOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            var type1 = args[0].GetMathType();
            var type2 = args[1].GetMathType();
            if (type1 != type2)
                return false.ToBoolean();

            if (type1 == Reals.Value)
            {
                var x = args[0].ToNumber().Value;
                var y = args[1].ToNumber().Value;
                return (x == y).ToBoolean();
            }
            else if (type1 == Strings.Value)
            {

                var x = args[0].ToStringValue().Value;
                var y = args[1].ToStringValue().Value;
                return (x == y).ToBoolean();
            }
            else if (type1 == Booleans.Value)
            {

                var x = args[0].ToBoolean().Value;
                var y = args[1].ToBoolean().Value;
                return (x == y).ToBoolean();
            }
            else if (type1.IsSubsetOf(AllVectors.Value))
            {
                var x = args[0].ToVector();
                var y = args[1].ToVector();
                if (x.Length != y.Length)
                    return false.ToBoolean();
                int i;
                var argArray = new IMathObject[2];
                for (i = 0; i < x.Length; i++)
                {
                    argArray[0] = x[i];
                    argArray[1] = y[i];
                    if (!CallFunction(f, argArray, env).ToBoolean())
                        return false.ToBoolean();
                }

                return true.ToBoolean();
            }
            else if (type1.IsSubsetOf(AllMatrices.Value))
            {
                var x = args[0].ToMatrix();
                var y = args[1].ToMatrix();
                if (x.RowCount != y.RowCount)
                    return false.ToBoolean();
                if (x.ColumnCount != y.ColumnCount)
                    return false.ToBoolean();
                int r, c;
                var argArray = new IMathObject[2];
                for (r = 0; r < x.RowCount; r++)
                for (c = 0; c < x.ColumnCount; c++)
                {
                    argArray[0] = x[r, c];
                    argArray[1] = y[r, c];
                    if (!CallFunction(f, argArray, env).ToBoolean())
                        return false.ToBoolean();
                }

                return true.ToBoolean();
            }

            throw new TypeException(
                null,
                $"Type not supported for equality comparisons: " +
                $"{type1.DisplayName}");
        }

        public IMathObject CallFunction(ExponentOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            var v0 = args[0];
            if (SquareMatrices.Value.Contains(v0))
            {
                var x = args[0].ToMatrix();
                var rv = Matrix.Identity(x.RowCount);
                var y = (int)args[1].ToNumber().Value;
                if (y == 0)
                    return rv;
                if (y < 0)
                {
                    x = (IMatrix)CallFunction(MatrixInverseFunction.Value,
                        new[] { x }, env);
                    y = -y;
                }

                int i;
                for (i = 0; i < y; i++)
                    rv = (Matrix)CallFunction(MultiplicationOperation.Value,
                        new[] { rv, x }, env);
                return rv;
            }

            if (Reals.Value.Contains(v0))
            {
                var x = args[0].ToNumber().Value;
                var y = args[1].ToNumber().Value;
                return ((float)Math.Pow(x, y)).ToNumber();
            }

            throw new ArgumentException(
                "Argument 0 wrong type: expected SquareMatrix or Real " +
                $"but got {v0.GetMathType()}");
        }

        public IMathObject CallFunction(FactorialFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            // TODO: check args
            var n = args[0].ToNumber().Value;
            if (n <= 1) return 1.ToNumber();
            var product = 1f;
            while (n > 0)
            {
                product *= n;
                n--;
            }

            return product.ToNumber();
        }

        public IMathObject CallFunction(FloorFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            return ((float)Math.Floor(args[0].ToNumber().Value)).ToNumber();
        }

        public IMathObject CallFunction(GreaterThanComparisonOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            var x = args[0].ToNumber().Value;
            var y = args[1].ToNumber().Value;
            return (x > y).ToBoolean();
        }

        public IMathObject CallFunction(
            GreaterThanOrEqualComparisonOperation f, IMathObject[] args,
            SolusEnvironment env)
        {
            var x = args[0].ToNumber().Value;
            var y = args[1].ToNumber().Value;
            return (x >= y).ToBoolean();
        }

        public IMathObject CallFunction(IfOperator ff, IMathObject[] args,
            SolusEnvironment env)
        {
            var eval = new BasicEvaluator();
            var value = eval.Eval((Expression)args[0], env).ToNumber().Value;
            if (value == 0 ||
                float.IsNaN(value) ||
                float.IsInfinity(value))
                return new Literal(eval.Eval((Expression)args[2], env));
            return new Literal(eval.Eval((Expression)args[1], env));
        }

        public IMathObject CallFunction(IsWellDefinedFunction ff,
            IMathObject[] args,SolusEnvironment env)
        {
            var ec = new ExpressionChecker();
            var expr = (Expression)args[0];
            return ec.IsWellDefined(expr, env, throws: false).ToBoolean();
        }

        public IMathObject CallFunction(IsWellFormedFunction ff,
            IMathObject[] args, SolusEnvironment env)
        {
            var ec = new ExpressionChecker();
            var expr = (Expression)args[0];
            return ec.IsWellFormed(expr, throws: false).ToBoolean();
        }

        public IMathObject CallFunction(LessThanComparisonOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            var x = args[0].ToNumber().Value;
            var y = args[1].ToNumber().Value;
            return (x < y).ToBoolean();
        }

        public IMathObject CallFunction(LessThanOrEqualComparisonOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            var x = args[0].ToNumber().Value;
            var y = args[1].ToNumber().Value;
            return (x <= y).ToBoolean();
        }

        public IMathObject CallFunction(LoadImageFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            var filename = args[0].ToStringValue().Value;
            return LoadImageFunction.LoadImage(filename);
        }

        public IMathObject CallFunction(Log10Function f, IMathObject[] args,
            SolusEnvironment env)
        {
            var arg0 = args[0].ToNumber().Value;
            if (arg0 <= 0)
                throw new OperandException(
                    "Argument must be positive");
            return ((float)Math.Log10(arg0)).ToNumber();
        }

        public IMathObject CallFunction(Log2Function f, IMathObject[] args,
            SolusEnvironment env)
        {
            var arg0 = args[0].ToNumber().Value;
            if (arg0 <= 0)
                throw new OperandException(
                    "Argument must be positive");
            return ((float)Math.Log(arg0, 2)).ToNumber();
        }

        public IMathObject CallFunction(LogarithmFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            var arg0 = args[0].ToNumber().Value;
            var arg1 = args[1].ToNumber().Value;
            if (arg0 <= 0)
                throw new OperandException("Argument must be positive");
            if (arg1 <= 0)
                throw new OperandException("Base must be positive");
            if (arg1 <= 1 && arg1 >= 1)
                throw new OperandException("Base must not be one");

            var rv = (float)Math.Log(arg0, arg1);
            return rv.ToNumber();
        }

        public IMathObject CallFunction(LogicalAndOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            var x = args[0].ToBoolean().Value;
            var y = args[1].ToBoolean().Value;
            return (x && y).ToBoolean();
        }

        public IMathObject CallFunction(LogicalOrOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            var x = args[0].ToBoolean().Value;
            var y = args[1].ToBoolean().Value;
            return (x || y).ToBoolean();
        }

        public IMathObject CallFunction(MatrixInverseFunction ff, IMathObject[] args,
            SolusEnvironment env)
        {
            var src = args[0].ToMatrix();
            int rr = src.RowCount;
            if (rr < 1)
                throw new OperandException();
            int cc = src.ColumnCount;
            if (cc < 1)
                throw new OperandException();
            if (rr!=cc)
                throw new OperandException();
            int ccc = cc * 2;
            var m = new float[rr, ccc];

            int r, c;
            for (r = 0; r < rr; r++)
            for (c = 0; c < cc; c++)
                m[r, c] = src[r, c].ToNumber().Value;
            for (r = 0; r < rr; r++)
                m[r, r + cc] = 1;

            GaussianElimination_InSitu(m);

            var rv = new float[rr, cc];
            for (r = 0; r < rr; r++)
            for (c = 0; c < cc; c++)
                rv[r, c] = m[r, c + cc];
            return new Matrix(rv);
        }

        public static void GaussianElimination_InSitu(float[,] m)
        {
            var nr = m.GetLength(0);
            var nc = m.GetLength(1);

            int r;
            int c;
            int pr = 0; // pivot row
            int pc = 0; // pivot column

            for (pr = 0; pr < nr; pr++)
            {
                while (pc < nc && m[pr, pc] == 0)
                {
                    for (r = pr; r < nr && m[r, pc] == 0; r++) ;
                    if (r < nr)
                    {
                        // swap rows r and pr
                        for (c = 0; c < nc; c++)
                            (m[r, c], m[pr, c]) = (m[pr, c], m[r, c]);
                    }
                    else
                    {
                        // no other non-zero values in this column, move to
                        // different column
                        pc++;
                        if (pc >= nc) break;
                    }
                }
                if (pc >= nc) break;

                var s = m[pr, pc];
                if (s == 0)
                    throw new DivideByZeroException();
                int c2;
                // scale the elements of the pivot row
                for (c2 = 0; c2 < nc; c2++)
                    m[pr, c2] /= s;

                // add/subtract pivot row from other rows
                for (r = 0; r < nr; r++)
                {
                    if (r == pr) continue;
                    var t = m[r, pc];
                    for (c2 = pc; c2 < nc; c2++)
                        m[r, c2] -= t * m[pr, c2];
                }

                pc++;
            }
        }

        public IMathObject CallFunction(MaximumFiniteFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            int i;
            float current = float.NaN;
            bool first = true;
            for (i = 0; i < args.Length; i++)
            {
                var value = args[i].ToNumber().Value;
                if (!float.IsInfinity(value) &&
                    !float.IsNaN(value))
                {
                    if (first)
                    {
                        current = value;
                        first = false;
                    }
                    else
                        current = Math.Max(current, value);
                }
            }

            return current.ToNumber();
        }

        public IMathObject CallFunction(MaximumFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            int i;
            var current = args[0].ToNumber().Value;
            for (i = 1; i < args.Length; i++)
                current = Math.Max(
                    current,
                    args[i].ToNumber().Value);
            return current.ToNumber();
        }

        public IMathObject CallFunction(MinimumFiniteFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            int i;
            float current = float.NaN;
            bool first = true;
            for (i = 0; i < args.Length; i++)
            {
                var value = args[i].ToNumber().Value;
                if (!float.IsInfinity(value) &&
                    !float.IsNaN(value))
                {
                    if (first)
                    {
                        current = value;
                        first = false;
                    }
                    else
                        current = Math.Min(current, value);
                }
            }

            return current.ToNumber();
        }

        public IMathObject CallFunction(MinimumFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            int i;
            var current = args[0].ToNumber().Value;
            for (i = 1; i < args.Length; i++)
                current = Math.Min(
                    current,
                    args[i].ToNumber().Value);
            return current.ToNumber();
        }

        public IMathObject CallFunction(ModularDivision f, IMathObject[] args,
            SolusEnvironment env)
        {
            var x = args[0].ToNumber().Value;
            var y = args[1].ToNumber().Value;
            if (y == 0)
                throw new OperandException("Division by zero");
            return ((long)x % (long)y).ToNumber();
        }

        public static IMatrix MultMatrices(IMatrix a, IMatrix b)
        {
            var values = new float[a.RowCount, b.ColumnCount];
            for (var r = 0; r < a.RowCount; r++)
            for (var c = 0; c < b.ColumnCount; c++)
            {
                values[r, c] = 0;
                int k;
                for (k = 0; k < a.ColumnCount; k++)
                    values[r, c] += a[r, k].ToFloat() * b[k, c].ToFloat();
            }

            return new Matrix(values);
        }

        public static IVector MultMatrixVector(IMatrix m, IVector v)
        {
            var values = new float[m.RowCount];
            for (var r = 0; r < m.RowCount; r++)
            {
                values[r] = 0;
                int k;
                for (k = 0; k < m.ColumnCount; k++)
                    values[r] += m[r, k].ToFloat() * v[k].ToFloat();
            }

            return new Vector(values);
        }

        public static IMatrix MultMatrixScalar(IMatrix m, float s)
        {
            var values = new float[m.RowCount, m.ColumnCount];
            for (var r = 0; r < m.RowCount; r++)
            for (var c = 0; c < m.ColumnCount; c++)
                values[r, c] = m[r, c].ToFloat() * s;
            return new Matrix(values);
        }

        public static IVector MultVectorScalar(IVector v, float s)
        {
            var values = new float[v.Length];
            for (var i = 0; i < v.Length; i++)
                values[i] = v[i].ToFloat() * s;
            return new Vector(values);
        }

        public IMathObject CallFunction(MultiplicationOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            var hasMatrix = false;
            var hasVector = false;
            var hasScalar = false;
            var nonScalars = new List<IMathObject>();
            foreach (var arg in args)
            {
                if (arg.IsIsScalar(env))
                {
                    hasScalar = true;
                }
                else if (arg.IsIsVector(env))
                {
                    hasVector = true;
                    nonScalars.Add(arg);
                }
                else if (arg.IsIsMatrix(env))
                {
                    hasMatrix = true;
                    nonScalars.Add(arg);
                }
            }

            float scalarValue = 1;
            foreach (var arg in args)
                if (arg.IsIsScalar(env))
                    scalarValue *= arg.ToNumber().Value;

            // ss+ -> scalar
            // s+m+s -> matrix with scalar
            // s+vs+ -> vector with scalar
            // s*vs*vs* -> error, unless row*column
            // s*vs*v(s*v)+s* -> error
            // (s*m)+s* -> matmult, possibly w/scalar
            // (s*m)+s*vs* s*v(s*m)+s* -> matvec, possibly w/scalar
            //
            // generally, all scalars can be shifted to the left
            // if there's more than one vector anywhere, probably an error
            // if there are more than two vectors, error
            // vectors and matrices must remain in order
            if (hasScalar && !hasMatrix && !hasVector)
                // simple scalar multiplication
                return scalarValue.ToNumber();

            if (hasMatrix)
            {
                // check for more than one vector
                var foundVector = false;
                var vectorIndex = -1;
                for (var i = 0; i < nonScalars.Count; i++)
                {
                    var arg = nonScalars[i];
                    if (arg.IsIsVector(env))
                    {
                        if (foundVector)
                            throw new TypeException("More than one vector");
                        foundVector = true;
                        vectorIndex = i;
                    }
                }

                if (foundVector)
                {
                    if (vectorIndex == 0)
                    {
                        // vm+
                        // vector is 1xM row vector
                        // first matrix is MxN
                        // last matrix is LxK
                        // result is 1xK vector
                        throw new NotImplementedException();
                    }

                    if (vectorIndex == nonScalars.Count - 1)
                    {
                        // m+v
                        // first matrix is LxK
                        // last matrix is MxN
                        // vector is Nx1 column vector
                        // result is Lx1 vector
                        var value = nonScalars[0].ToMatrix();
                        int i;
                        for (i = 1; i < nonScalars.Count - 1; i++)
                            value = MultMatrices(value, nonScalars[i].ToMatrix());
                        var rv = MultMatrixVector(value, nonScalars[i].ToVector());
                        if (hasScalar)
                            rv = MultVectorScalar(rv, scalarValue);
                        return rv;
                    }

                    // m+vm+
                    // last of the first
                    throw new NotImplementedException();
                }
                else
                {
                    // m+
                    // first matrix is LxK
                    // last matrix is MxN
                    // result is LxN matrix
                    var value = nonScalars[0].ToMatrix();
                    for (var i = 1; i < nonScalars.Count; i++)
                        value = MultMatrices(value, nonScalars[i].ToMatrix());
                    if (hasScalar)
                        value = MultMatrixScalar(value, scalarValue);
                    return value;
                }
            }
            else if (hasVector)
                // one vector with any number of scalars
                // s+vs*
                // vs+
                return MultVectorScalar(nonScalars[0].ToVector(), scalarValue);

            throw new TypeException("???");
        }

        public IMathObject CallFunction(NaturalLogarithmFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            var arg0 = args[0].ToNumber().Value;
            if (arg0 <= 0)
                throw new OperandException(
                    "Argument must be positive");
            return ((float)Math.Log(arg0)).ToNumber();
        }

        public IMathObject CallFunction(NegationOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            var arg = args[0];
            if (arg.IsIsScalar(env))
                return (-arg.ToNumber().Value).ToNumber();

            if (arg.IsIsVector(env))
            {
                var v = arg.ToVector();
                var values = new float[v.Length];
                for (int i = 0; i < v.Length; i++)
                    values[i] = -v[i].ToNumber().Value;
                return new Vector(values);
            }

            if (arg.IsIsMatrix(env))
            {
                var m = arg.ToMatrix();
                var values = new float[m.RowCount, m.ColumnCount];
                for (int r = 0; r < m.RowCount; r++)
                for (int c = 0; c < m.ColumnCount; c++)
                    values[r, c] = -m[r, c].ToNumber().Value;
                return new Matrix(values);
            }

            throw new InvalidOperationException(
                $"Unrecognized argument type: {arg.GetMathType()}");
        }

        public IMathObject CallFunction(NotEqualComparisonOperation f,
            IMathObject[] args, SolusEnvironment env)
        {
            var type1 = args[0].GetMathType();
            var type2 = args[1].GetMathType();
            if (type1 != type2)
                return true.ToBoolean();

            if (type1 == Reals.Value)
            {
                var x = args[0].ToNumber().Value;
                var y = args[1].ToNumber().Value;
                return (x != y).ToBoolean();
            }
            else if (type1 == Strings.Value)
            {

                var x = args[0].ToStringValue().Value;
                var y = args[1].ToStringValue().Value;
                return (x != y).ToBoolean();
            }
            else if (type1 == Booleans.Value)
            {

                var x = args[0].ToBoolean().Value;
                var y = args[1].ToBoolean().Value;
                return (x != y).ToBoolean();
            }
            else if (type1.IsSubsetOf(AllVectors.Value))
            {
                var x = args[0].ToVector();
                var y = args[1].ToVector();
                if (x.Length != y.Length)
                    return true.ToBoolean();
                int i;
                var argArray = new IMathObject[2];
                for (i = 0; i < x.Length; i++)
                {
                    argArray[0] = x[i];
                    argArray[1] = y[i];
                    if (CallFunction(f, argArray, env).ToBoolean())
                        return true.ToBoolean();
                }

                return false.ToBoolean();
            }
            else if (type1.IsSubsetOf(AllMatrices.Value))
            {
                var x = args[0].ToMatrix();
                var y = args[1].ToMatrix();
                if (x.RowCount != y.RowCount)
                    return true.ToBoolean();
                if (x.ColumnCount != y.ColumnCount)
                    return true.ToBoolean();
                int r, c;
                var argArray = new IMathObject[2];
                for (r = 0; r < x.RowCount; r++)
                for (c = 0; c < x.ColumnCount; c++)
                {
                    argArray[0] = x[r, c];
                    argArray[1] = y[r, c];
                    if (CallFunction(f, argArray, env).ToBoolean())
                        return true.ToBoolean();
                }

                return false.ToBoolean();
            }

            throw new TypeException(
                null,
                $"Type not supported for equality comparisons: " +
                $"{type1.DisplayName}");
        }

        public IMathObject CallFunction(ParseExprFunction ff,
            IMathObject[] args, SolusEnvironment env)
        {
            var s = args[0].ToStringValue();
            return ParseExprFunction.Value.ParseExpr(s.Value);
        }

        public IMathObject CallFunction(RandFunction mm, IMathObject[] args,
            SolusEnvironment env)
        {
            return ((float)RandFunction.Source.NextDouble()).ToNumber();
        }

        public IMathObject CallFunction(SecantFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            return
                ((float)(1 / Math.Cos(args[0].ToNumber().Value))).ToNumber();
        }

        public IMathObject CallFunction(SeqFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            return new Sequence(args);
        }

        public IMathObject CallFunction(SineFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            return ((float)Math.Sin(args[0].ToNumber().Value)).ToNumber();
        }

        public IMathObject CallFunction(SizeFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            // TODO: this function should be able to operate on things that
            // aren't IMathObject, namely TensorExpression
            var arg = args[0];
            if (arg.IsIsString(env) || arg.IsIsVector(env) ||
                arg.IsIsMatrix(env))
                return arg.GetDimensions(env).ToVector();

            return null;
        }

        public IMathObject CallFunction(SqrtFunction f, IMathObject[] args,
            SolusEnvironment env)
        {
            return CallFunction(ExponentOperation.Value,
                new[] { args[0], 0.5f.ToNumber() }, env);
        }

        public IMathObject CallFunction(SubstFunction ff, IMathObject[] args,
            SolusEnvironment env)
        {
            var subst = new SubstTransformer();
            var cleanup = new CleanUpTransformer();
            var var = ((VariableAccess)args[1]).VariableName;
            return cleanup.CleanUp(
                subst.Subst((Expression)args[0], var, (Expression)args[2]));
        }

        public IMathObject CallFunction(TangentFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            return ((float)Math.Tan(args[0].ToNumber().Value)).ToNumber();
        }

        public IMathObject CallFunction(UnitStepFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            if (args[0].ToNumber().Value >= 0)
                return new Number(1);
            return new Number(0);
        }

        private SolusEnvironment _udfParentEnvCache;
        private SolusEnvironment _udfChildCache;

        public IMathObject CallFunction(UserDefinedFunction f,
            IMathObject[] args, SolusEnvironment env)
        {
            if (_udfChildCache == null ||
                env != _udfParentEnvCache)
            {
                _udfChildCache = env.CreateChildEnvironment();
                _udfParentEnvCache = env;
            }

            var env2 = _udfChildCache;

            int i;
            for (i = 0; i < f.Parameters.Count; i++)
            {
                env2.SetVariable(f.Parameters[i].Name, args[i]);
            }

            return Eval(f.Expression, env2);
        }
    }
}
