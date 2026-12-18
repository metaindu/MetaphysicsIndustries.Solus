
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

using MetaphysicsIndustries.Solus.Evaluators;
using MetaphysicsIndustries.Solus.Expressions;
using MetaphysicsIndustries.Solus.Functions;
using MetaphysicsIndustries.Solus.Values;
using NUnit.Framework;

namespace MetaphysicsIndustries.Solus.Test.EvaluatorsT.CommonT.
    FunctionsT.ExponentOperationT
{
    [TestFixture(typeof(BasicEvaluator))]
    // [TestFixture(typeof(CompilingEvaluator))]
    public class EvalExponentOperationTest<T>
        where T : IEvaluator, new()
    {
        [Test]
        [TestCase(0, 1, 0)]
        [TestCase(0, 2, 0)]
        [TestCase(1, -1, 1)]
        [TestCase(1, -0.5f, 1)]
        [TestCase(1, 0, 1)]
        [TestCase(1, 0.5f, 1)]
        [TestCase(1, 1, 1)]
        [TestCase(1, 2, 1)]
        [TestCase(1, 3, 1)]
        [TestCase(1, 4, 1)]
        [TestCase(2, -1, 0.5f)]
        [TestCase(2, -0.5f, 0.707106781186548f)]
        [TestCase(2, 0, 1)]
        [TestCase(2, 0.5f, 1.414213562373095f)]
        [TestCase(2, 1, 2)]
        [TestCase(2, 2, 4)]
        [TestCase(2, 3, 8)]
        [TestCase(2, 4, 16)]
        [TestCase(1.234f, 5.678f, 3.299798925315966f)]
        [TestCase(-1, -1, -1)]
        [TestCase(-1, 0, 1)]
        [TestCase(-1, 1, -1)]
        [TestCase(-1, 2, 1)]
        [TestCase(-1, 3, -1)]
        [TestCase(-1, 4, 1)]
        [TestCase(-2, -1, -0.5f)]
        [TestCase(-2, 0, 1)]
        [TestCase(-2, 1, -2)]
        [TestCase(-2, 2, 4)]
        [TestCase(-2, 3, -8)]
        [TestCase(-2, 4, 16)]
        // TODO: divide by zero: infinity or throws?
        // [TestCase(0, -1, )]
        // [TestCase(0, -2, )]
        // TODO: sqrt(-1) currently NaN
        // TODO: complex numbers
        public void ExponentOperationValueYieldsValue(
            float b, float exponent, float expected)
        {
            // given
            var f = ExponentOperation.Value;
            var args = new Expression[] { new Literal(b), new Literal(exponent) };
            var eval = Util.CreateEvaluator<T>();
            var expr = new FunctionCall(f, args);
            // when
            var result = eval.Eval(expr, null);
            // then
            Assert.IsTrue(result.IsScalar(null));
            Assert.That(result.ToFloat(),
                Is.EqualTo(expected).Within(0.000001f));
        }

        static Matrix M(int columnCount, params float[] values)
        {
            var rowCount = values.Length / columnCount +
                           (values.Length % columnCount == 0 ? 0 : 1);
            var f = new float[rowCount, columnCount];
            int r, c;
            int i = 0;
            for (r = 0; r < rowCount; r++)
            for (c = 0; c < columnCount; c++)
                f[r, c] = values[i++];
            return new Matrix(f);
        }

        [Test]
        [TestCase(2, new float[] { 2, 0, 0, 2 }, 1, 2, new float[] { 2, 0, 0, 2 })]
        [TestCase(2, new float[] { 2, 0, 0, 2 }, 2, 2, new float[] { 4, 0, 0, 4 })]
        [TestCase(2, new float[] { 2, 0, 0, 2 }, 3, 2, new float[] { 8, 0, 0, 8 })]
        [TestCase(2, new float[] { 2, 0, 0, 2 }, 0, 2, new float[] { 1, 0, 0, 1 })]
        [TestCase(2, new float[] { 2, 0, 0, 2 }, -1, 2, new float[] { 0.5f, 0, 0, 0.5f })]
        [TestCase(2, new float[] { 2, 0, 0, 2 }, -2, 2, new float[] { 0.25f, 0, 0, 0.25f })]
        [TestCase(2, new float[] { 2, 0, 0, 2 }, -3, 2, new float[] { 0.125f, 0, 0, 0.125f })]
        [TestCase(2, new float[] { 3, 0, 0, 3 }, 2, 2, new float[] { 9, 0, 0, 9 })]
        [TestCase(2, new float[] { 0, 2, 2, 0 }, 2, 2, new float[] { 4, 0, 0, 4 })]
        [TestCase(2, new float[] { 0, 2, 2, 0 }, 3, 2, new float[] { 0, 8, 8, 0 })]
        public void MatrixBaseWithIntegerPowerYieldsValue(
            int nc1, float[] values, float exponent, int nc2, float[] expectedValues)
        {
            // given
            var m = M(nc1, values);
            var expected = M(nc2, expectedValues);
            var args = new Expression[] { new Literal(m), new Literal(exponent) };
            var eval = Util.CreateEvaluator<T>();
            var expr = new FunctionCall(ExponentOperation.Value, args);
            // when
            var result = eval.Eval(expr, null);
            // then
            Assert.IsTrue(result.IsMatrix(null));
            Assert.That((Matrix)result.ToMatrix(),
                Is.EqualTo(expected));
        }
    }
}
