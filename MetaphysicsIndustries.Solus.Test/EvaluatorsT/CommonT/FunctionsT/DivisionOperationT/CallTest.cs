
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

using MetaphysicsIndustries.Solus.Evaluators;
using MetaphysicsIndustries.Solus.Exceptions;
using MetaphysicsIndustries.Solus.Expressions;
using MetaphysicsIndustries.Solus.Functions;
using MetaphysicsIndustries.Solus.Values;
using NUnit.Framework;

namespace MetaphysicsIndustries.Solus.Test.EvaluatorsT.CommonT.
    FunctionsT.DivisionOperationT
{
    [TestFixture(typeof(BasicEvaluator))]
    // [TestFixture(typeof(CompilingEvaluator))]
    public class EvalDivisionOperationTest<T>
        where T : IEvaluator, new()
    {
        public readonly DivisionOperation F = DivisionOperation.Value;

        [Test]
        [TestCase(0, 1, 0)]
        [TestCase(0, 2, 0)]
        [TestCase(0, -1, 0)]
        [TestCase(0, -2, 0)]
        [TestCase(1, 1, 1)]
        [TestCase(1, 2, 0.5f)]
        [TestCase(1, 3, 0.333333333333333f)]
        [TestCase(1, 4, 0.25f)]
        [TestCase(2, 1, 2)]
        [TestCase(2, 2, 1)]
        [TestCase(2, 3, 0.666666666666667f)]
        [TestCase(2, 4, 0.5f)]
        [TestCase(1, -2, -0.5f)]
        [TestCase(-1, 2, -0.5f)]
        [TestCase(-1, -2, 0.5f)]
        public void DivisionOperationValueYieldsValue(
            float dividend, float divisor, float expected)
        {
            // given
            var f = DivisionOperation.Value;
            var args = new Expression[]
            {
                new Literal(dividend),
                new Literal(divisor)
            };
            var eval = Util.CreateEvaluator<T>();
            var expr = new FunctionCall(F, args);
            // when
            var result = eval.Eval(expr, null);
            // then
            Assert.IsTrue(result.IsScalar(null));
            Assert.That(result.ToFloat(),
                Is.EqualTo(expected).Within(0.000001f));
        }

        [Test]
        public void ScalarByMatrixReturnsMatrixInverse()
        {
            var args = new Expression[]
            {
                new Literal(2),
                new Literal(new Matrix(new float[,]
                {
                    { 2, 0 },
                    { 0, 4 }
                })),
            };
            var eval = Util.CreateEvaluator<T>();
            var expr = new FunctionCall(F, args);
            // when
            var rv = eval.Eval(expr, null);
            // then
            Assert.That(rv, Is.Not.Null);
            Assert.That(rv, Is.InstanceOf<Matrix>());
            var m = rv.ToMatrix();
            var mm = new Matrix(new float[,]
            {
                { 1, 0 },
                { 0, 0.5f },
            });
            Assert.That(m, Is.EqualTo(mm));
        }

        [Test]
        public void VectorByScalarReturnsVector()
        {
            var args = new Expression[]
            {
                new Literal(new Vector2(2, 3)),
                new Literal(2)
            };
            var eval = Util.CreateEvaluator<T>();
            var expr = new FunctionCall(F, args);
            // when
            var rv = eval.Eval(expr, null);
            // then
            Assert.That(rv, Is.Not.Null);
            Assert.That(rv, Is.InstanceOf<Vector2>());
            var v = rv.ToVector();
            Assert.That(v, Is.EqualTo(new Vector2(1, 1.5f)));
        }

        [Test]
        public void MatrixByScalarReturnsMatrix()
        {
            var args = new Expression[]
            {
                new Literal(new Matrix(new float[,]
                {
                    { 3, 5 },
                    { 7, 11 },
                })),
                new Literal(2),
            };
            var eval = Util.CreateEvaluator<T>();
            var expr = new FunctionCall(F, args);
            // when
            var rv = eval.Eval(expr, null);
            // then
            Assert.That(rv, Is.Not.Null);
            Assert.That(rv, Is.InstanceOf<Matrix>());
            var m = rv.ToMatrix();
            var mm = new Matrix(new float[,]
            {
                { 1.5f, 2.5f },
                { 3.5f, 5.5f },
            });
            Assert.That(m, Is.EqualTo(mm));
        }

        [Test]
        public void MatrixByMatchingMatrixReturnsMatrix1()
        {
            var args = new Expression[]
            {
                new Literal(new Matrix(new float[,]
                {
                    { 3, 0 },
                    { 0, 5 },
                })),
                new Literal(new Matrix(new float[,]
                {
                    { 2, 0 },
                    { 0, 4 },
                })),
            };
            var eval = Util.CreateEvaluator<T>();
            var expr = new FunctionCall(F, args);
            // when
            var rv = eval.Eval(expr, null);
            // then
            Assert.That(rv, Is.Not.Null);
            Assert.That(rv, Is.InstanceOf<Matrix>());
            var m = rv.ToMatrix();
            var mm = new Matrix(new float[,]
            {
                { 1.5f, 0 },
                { 0, 1.25f },
            });
            Assert.That(m, Is.EqualTo(mm));
        }

        [Test]
        public void MatrixByMatchingMatrixReturnsMatrix2()
        {
            var args = new Expression[]
            {
                new Literal(new Matrix(new float[,]
                {
                    { 2, 3, },
                    { 5, 7 },
                    { 11, 13 },
                })),
                new Literal(new Matrix(new float[,]
                {
                    { 2, 0 },
                    { 0, 4 },
                })),
            };
            var eval = Util.CreateEvaluator<T>();
            var expr = new FunctionCall(F, args);
            // when
            var rv = eval.Eval(expr, null);
            // then
            Assert.That(rv, Is.Not.Null);
            Assert.That(rv, Is.InstanceOf<Matrix>());
            var m = rv.ToMatrix();
            var mm = new Matrix(new float[,]
            {
                { 1, 0.75f },
                { 2.5f, 1.75f },
                { 5.5f, 3.25f },
            });
            Assert.That(m, Is.EqualTo(mm));
        }

        [Test]
        public void DivisionOperationDivideByZeroThrows()
        {
            // given
            var f = DivisionOperation.Value;
            var args = new Expression[] { new Literal(1), new Literal(0) };
            var eval = Util.CreateEvaluator<T>();
            var expr = new FunctionCall(F, args);
            // expect
            var ex = Assert.Throws<OperandException>(
                () => eval.Eval(expr, null));
            // and
            Assert.That(ex.Message, Is.EqualTo("Division by zero"));
        }
    }
}
