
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
using MetaphysicsIndustries.Solus.Evaluators;
using MetaphysicsIndustries.Solus.Exceptions;
using MetaphysicsIndustries.Solus.Expressions;
using MetaphysicsIndustries.Solus.Functions;
using MetaphysicsIndustries.Solus.Sets;
using MetaphysicsIndustries.Solus.Values;
using NUnit.Framework;

namespace MetaphysicsIndustries.Solus.Test.EvaluatorsT.CommonT.
    FunctionsT.DeterminantFunctionT;

[TestFixture(typeof(BasicEvaluator))]
public class CallTest<T> where T : IEvaluator, new()
{
    [Test]
    public void M11()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[,] { { 3 } });
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(Reals.Value.Contains(v));
        var n = v.ToNumber().Value;
        Assert.That(n, Is.EqualTo(3));
    }

    [Test]
    public void M22()
    {
        // given
        var eval = new T();
        var m = new Matrix(new[,] { { -1, 1.5f }, { 1, -1 } });
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(Reals.Value.Contains(v));
        var n = v.ToNumber().Value;
        Assert.That(n, Is.EqualTo(-0.5f));
    }

    [Test]
    public void M33()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[,]
        {
            { 1, 0, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 },
        });
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(Reals.Value.Contains(v));
        var n = v.ToNumber().Value;
        Assert.That(n, Is.EqualTo(-12));
    }

    [Test]
    public void M44()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[,]
        {
            { 1, 3, 5, 9 },
            { 1, 3, 1, 7 },
            { 4, 3, 9, 7 },
            { 5, 2, 0, 9 },
        });
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(Reals.Value.Contains(v));
        var n = v.ToNumber().Value;
        Assert.That(n, Is.EqualTo(-376));
    }

    [Test]
    public void Identity2()
    {
        // given
        var eval = new T();
        var m = Matrix.Identity2;
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(Reals.Value.Contains(v));
        var n = v.ToNumber().Value;
        Assert.That(n, Is.EqualTo(1));
    }

    [Test]
    public void Identity3()
    {
        // given
        var eval = new T();
        var m = Matrix.Identity3;
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(Reals.Value.Contains(v));
        var n = v.ToNumber().Value;
        Assert.That(n, Is.EqualTo(1));
    }

    [Test]
    public void Identity4()
    {
        // given
        var eval = new T();
        var m = Matrix.Identity4;
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(Reals.Value.Contains(v));
        var n = v.ToNumber().Value;
        Assert.That(n, Is.EqualTo(1));
    }

    [Test]
    public void Diagonal()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[,]
        {
            { 2, 0, 0 },
            { 0, 3, 0 },
            { 0, 0, 5 },
        });
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(Reals.Value.Contains(v));
        var n = v.ToNumber().Value;
        Assert.That(n, Is.EqualTo(30));
    }

    [Test]
    public void NonInvertible()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[,]
        {
            { 1, 0, 0 },
            { 0, 1, 0 },
            { 0, 0, 0 },
        });
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // when
        var rv = eval.Eval(expr, env);
        // then
        Assert.That(rv, Is.TypeOf<Literal>());
        var literal = (Literal)rv;
        var v = literal.Value;
        Assert.That(Reals.Value.Contains(v));
        var n = v.ToNumber().Value;
        Assert.That(n, Is.EqualTo(0));
    }

    [Test]
    public void ZeroMatrixThrows()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[0, 0] { });
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // expect
        var ex = Assert.Throws<ArgumentException>(() => eval.Eval(expr, env));
        // and
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Message,
            Is.EqualTo("Matrix must have positive dimensions"));
    }

    [Test]
    public void NonSquareMatrixThrows()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[,]
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
        });
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // expect
        var ex = Assert.Throws<TypeException>(
            () => eval.Eval(expr, env));
        // and
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Message, 
            Does.Contain("expected Matrix(N,N) but got Matrix(2, 3)"));
    }

    [Test]
    public void GreaterThanFourNotImplemented()
    {
        // given
        var eval = new T();
        var m = new Matrix(new float[,]
        {
            { 1, 2, 3, 4, 5 },
            { 6, 7, 8, 9, 10 },
            { 11, 12, 13, 14, 15 },
            { 16, 17, 18, 19, 20 },
            { 21, 22, 23, 24, 25 },
        });
        var expr = new FunctionCall(DeterminantFunction.Value, new Literal(m));
        var env = new SolusEnvironment();
        // expect
        var ex = Assert.Throws<NotImplementedException>(
            () => eval.Eval(expr, env));
        // and
        Assert.That(ex, Is.Not.Null);
    }
}