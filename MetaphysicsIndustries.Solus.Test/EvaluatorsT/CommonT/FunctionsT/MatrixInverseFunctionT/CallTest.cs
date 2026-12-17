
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
using MetaphysicsIndustries.Solus.Expressions;
using MetaphysicsIndustries.Solus.Functions;
using MetaphysicsIndustries.Solus.Values;
using NUnit.Framework;

namespace MetaphysicsIndustries.Solus.Test.EvaluatorsT.CommonT.
    FunctionsT.MatrixInverseFunctionT;

[TestFixture(typeof(BasicEvaluator))]
public class CallTest<T> where T : IEvaluator, new()
{
    [Test]
    public void InvertsMatrixM2x2()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[2, 2] { { -1, 1.5f }, { 1, -1 } });
        var expr = new FunctionCall(MatrixInverseFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(v, Is.TypeOf<Matrix>());
        var m2 = v.ToMatrix();
        Assert.That(m2.RowCount, Is.EqualTo(2));
        Assert.That(m2.ColumnCount, Is.EqualTo(2));
        Assert.That(m2[0, 0].ToNumber().Value, Is.EqualTo(2));
        Assert.That(m2[0, 1].ToNumber().Value, Is.EqualTo(3));
        Assert.That(m2[1, 0].ToNumber().Value, Is.EqualTo(2));
        Assert.That(m2[1, 1].ToNumber().Value, Is.EqualTo(2));
    }

    [Test]
    public void InvertsMatrixM3x3()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[3, 3]
        {
            { -1, 0, 1 },
            { 2, -1, 2 },
            { -1, 2, 1 },
        });
        var expr = new FunctionCall(MatrixInverseFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(v, Is.TypeOf<Matrix>());
        var m2 = v.ToMatrix();
        Assert.That(m2.RowCount, Is.EqualTo(3));
        Assert.That(m2.ColumnCount, Is.EqualTo(3));
        var x = ((BasicEvaluator)(IEvaluator)eval).CallFunction(MultiplicationOperation.Value, new IMathObject[] { m, m2 }, env);
        Assert.That(m2[0, 0].ToNumber().Value, Is.EqualTo(-5 / 8f));
        Assert.That(m2[0, 1].ToNumber().Value, Is.EqualTo(1 / 4f));
        Assert.That(m2[0, 2].ToNumber().Value, Is.EqualTo(1 / 8f));
        Assert.That(m2[1, 0].ToNumber().Value, Is.EqualTo(-1 / 2f));
        Assert.That(m2[1, 1].ToNumber().Value, Is.EqualTo(0));
        Assert.That(m2[1, 2].ToNumber().Value, Is.EqualTo(1 / 2f));
        Assert.That(m2[2, 0].ToNumber().Value, Is.EqualTo(3 / 8f));
        Assert.That(m2[2, 1].ToNumber().Value, Is.EqualTo(1 / 4f));
        Assert.That(m2[2, 2].ToNumber().Value, Is.EqualTo(1 / 8f));
    }

    [Test]
    public void InvertsMatrixM3x3_2()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[3, 3]
        {
            { -1, -1, 1 },
            { 2, 0, -2 },
            { 1, 1, 1 },
        });
        var expr = new FunctionCall(MatrixInverseFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(v, Is.TypeOf<Matrix>());
        var m2 = v.ToMatrix();
        Assert.That(m2.RowCount, Is.EqualTo(3));
        Assert.That(m2.ColumnCount, Is.EqualTo(3));
        var x = ((BasicEvaluator)(IEvaluator)eval).CallFunction(MultiplicationOperation.Value, new IMathObject[] { m, m2 }, env);
        Assert.Multiple(() =>
        {
            Assert.That(m2[0, 0].ToNumber().Value, Is.EqualTo(1/2f));
            Assert.That(m2[0, 1].ToNumber().Value, Is.EqualTo(1 / 2f));
            Assert.That(m2[0, 2].ToNumber().Value, Is.EqualTo(1 / 2f));
            Assert.That(m2[1, 0].ToNumber().Value, Is.EqualTo(-1 ));
            Assert.That(m2[1, 1].ToNumber().Value, Is.EqualTo(-1/2f));
            Assert.That(m2[1, 2].ToNumber().Value, Is.EqualTo(0));
            Assert.That(m2[2, 0].ToNumber().Value, Is.EqualTo(1/2f));
            Assert.That(m2[2, 1].ToNumber().Value, Is.EqualTo(0));
            Assert.That(m2[2, 2].ToNumber().Value, Is.EqualTo(1 / 2f));
        });
    }

    [Test]
    public void InvertsMatrixM4x4()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[,]
        {
            { 1,0,1,2 },
            { -1,1,2,0 },
            { -2,0,1,2},
            {0,0,0,1},
        });
        var expr = new FunctionCall(MatrixInverseFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(v, Is.TypeOf<Matrix>());
        var m2 = v.ToMatrix();
        Assert.That(m2.RowCount, Is.EqualTo(4));
        Assert.That(m2.ColumnCount, Is.EqualTo(4));

        var x = ((BasicEvaluator)(IEvaluator)eval).CallFunction(MultiplicationOperation.Value, new IMathObject[] { m, m2 }, env);
        var xm = (Matrix)x;
        // Assert.That(xm,Is.EqualTo(Matrix.Identity4));

        Assert.That(m2[0, 0].ToNumber().Value, Is.EqualTo(1 / 3f).Within(0.0000001f));
        Assert.That(m2[0, 1].ToNumber().Value, Is.EqualTo(0));
        Assert.That(m2[0, 2].ToNumber().Value, Is.EqualTo(-1/3f));
        Assert.That(m2[0, 3].ToNumber().Value, Is.EqualTo(0));
        Assert.That(m2[1, 0].ToNumber().Value, Is.EqualTo(-1));
        Assert.That(m2[1, 1].ToNumber().Value, Is.EqualTo(1));
        Assert.That(m2[1, 2].ToNumber().Value, Is.EqualTo(-1));
        Assert.That(m2[1, 3].ToNumber().Value, Is.EqualTo(4));
        Assert.That(m2[2, 0].ToNumber().Value, Is.EqualTo(2/3f));
        Assert.That(m2[2, 1].ToNumber().Value, Is.EqualTo(0));
        Assert.That(m2[2, 2].ToNumber().Value, Is.EqualTo(1/3f));
        Assert.That(m2[2, 3].ToNumber().Value, Is.EqualTo(-2));
        Assert.That(m2[3, 0].ToNumber().Value, Is.EqualTo(0));
        Assert.That(m2[3, 1].ToNumber().Value, Is.EqualTo(0));
        Assert.That(m2[3, 2].ToNumber().Value, Is.EqualTo(0));
        Assert.That(m2[3, 3].ToNumber().Value, Is.EqualTo(1));
    }

    [Test]
    public void Identity2()
    {
        // given
        var eval = new T();
        var m = Matrix.Identity2;
        var expr = new FunctionCall(MatrixInverseFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(v, Is.TypeOf<Matrix>());
        var m2 = v.ToMatrix();
        Assert.That(m2, Is.EqualTo(Matrix.Identity2));
    }

    [Test]
    public void Identity3()
    {
        // given
        var eval = new T();
        var m = Matrix.Identity3;
        var expr = new FunctionCall(MatrixInverseFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(v, Is.TypeOf<Matrix>());
        var m2 = v.ToMatrix();
        Assert.That(m2, Is.EqualTo(Matrix.Identity3));
    }

    [Test]
    public void Identity4()
    {
        // given
        var eval = new T();
        var m = Matrix.Identity4;
        var expr = new FunctionCall(MatrixInverseFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(v, Is.TypeOf<Matrix>());
        var m2 = v.ToMatrix();
        Assert.That(m2, Is.EqualTo(Matrix.Identity4));
    }

    [Test]
    public void Identity5()
    {
        // given
        var eval = new T();
        var m = Matrix.Identity(5);
        var expr = new FunctionCall(MatrixInverseFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(v, Is.TypeOf<Matrix>());
        var m2 = v.ToMatrix();
        Assert.That(m2, Is.EqualTo(m));
    }

    [Test]
    public void SwapRows()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[,]
        {
            { 0, 1 },
            { 1, 0 },
        });
        var expr = new FunctionCall(MatrixInverseFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(v, Is.TypeOf<Matrix>());
        var m2 = v.ToMatrix();
        Assert.That(m2, Is.EqualTo(m));
    }

    [Test]
    public void GaussianElimination1()
    {
        // given
        var m = new float[,]
        {
            { 1, 0 },
            { 0, 1 },
        };
        // when
        BasicEvaluator.GaussianElimination_InSitu(m);
        // then
        Assert.That(m, Is.EqualTo(new float[,] { { 1, 0 }, { 0, 1 } }));
    }

    [Test]
    public void GaussianElimination2()
    {
        // given
        var m = new float[,]
        {
            { 1, 0, 1 },
            { 0, 0, 1 },
        };
        // when
        BasicEvaluator.GaussianElimination_InSitu(m);
        // then
        Assert.That(m,
            Is.EqualTo(new float[,] { { 1, 0, 0 }, { 0, 0, 1 } }));
    }

    [Test]
    public void GaussianElimination3()
    {
        // given
        var m = new float[,]
        {
            { 1, 2, 3 },
            { 2, 4, 6 },
            { 1, 1, 1 },
        };
        // when
        BasicEvaluator.GaussianElimination_InSitu(m);
        // then
        Assert.That(m,
            Is.EqualTo(new float[,]
            {
                { 1, 0, -1 },
                { 0, 1, 2 },
                { 0, 0, 0 },
            }));
    }
}
