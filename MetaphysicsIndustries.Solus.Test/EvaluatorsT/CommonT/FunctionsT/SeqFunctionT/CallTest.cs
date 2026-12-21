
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
using MetaphysicsIndustries.Solus.Evaluators;
using MetaphysicsIndustries.Solus.Expressions;
using MetaphysicsIndustries.Solus.Functions;
using MetaphysicsIndustries.Solus.Sets;
using MetaphysicsIndustries.Solus.Values;
using NUnit.Framework;

namespace MetaphysicsIndustries.Solus.Test.EvaluatorsT.CommonT.
    FunctionsT.SeqFunctionT;

[TestFixture(typeof(BasicEvaluator))]
// [TestFixture(typeof(CompilingEvaluator))]
public class EvalSeqFunctionTest<T>
    where T : IEvaluator, new()
{
    [Test]
    public void EmptyListYieldsValue()
    {
        // given
        var args = Array.Empty<Expression>();
        var eval = Util.CreateEvaluator<T>();
        var expr = new FunctionCall(SeqFunction.Value, args);
        // when
        var result = eval.Eval(expr, null);
        // then
        Assert.IsTrue(result.IsSequence(null));
        var s = result.ToSequence();
        Assert.That(s.Count, Is.EqualTo(0));
    }

    [Test]
    public void OneItemYieldsValue()
    {
        // given
        var args = new Expression[]
        {
            new Literal(1),
        };
        var eval = Util.CreateEvaluator<T>();
        var expr = new FunctionCall(SeqFunction.Value, args);
        // when
        var result = eval.Eval(expr, null);
        // then
        Assert.IsTrue(result.IsSequence(null));
        var s = result.ToSequence();
        Assert.That(s.Count, Is.EqualTo(1));
        Assert.That(s[0], Is.TypeOf<Number>());
        Assert.That(s[0].ToNumber().Value, Is.EqualTo(1));
    }

    [Test]
    public void TwoItemsYieldsValue()
    {
        // given
        var args = new Expression[]
        {
            new Literal(1),
            new Literal(2),
        };
        var eval = Util.CreateEvaluator<T>();
        var expr = new FunctionCall(SeqFunction.Value, args);
        // when
        var result = eval.Eval(expr, null);
        // then
        Assert.IsTrue(result.IsSequence(null));
        var s = result.ToSequence();
        Assert.That(s.Count, Is.EqualTo(2));
        Assert.That(s[0], Is.TypeOf<Number>());
        Assert.That(s[0].ToNumber().Value, Is.EqualTo(1));
        Assert.That(s[1], Is.TypeOf<Number>());
        Assert.That(s[1].ToNumber().Value, Is.EqualTo(2));
    }

    [Test]
    public void ThreeItemsYieldsValue()
    {
        // given
        var args = new Expression[]
        {
            new Literal(1),
            new Literal(2),
            new Literal(3),
        };
        var eval = Util.CreateEvaluator<T>();
        var expr = new FunctionCall(SeqFunction.Value, args);
        // when
        var result = eval.Eval(expr, null);
        // then
        Assert.IsTrue(result.IsSequence(null));
        var s = result.ToSequence();
        Assert.That(s.Count, Is.EqualTo(3));
        Assert.That(s[0], Is.TypeOf<Number>());
        Assert.That(s[0].ToNumber().Value, Is.EqualTo(1));
        Assert.That(s[1], Is.TypeOf<Number>());
        Assert.That(s[1].ToNumber().Value, Is.EqualTo(2));
        Assert.That(s[2], Is.TypeOf<Number>());
        Assert.That(s[2].ToNumber().Value, Is.EqualTo(3));
    }
    [Test]
    public void NonNumbersYieldsValue()
    {
        // given
        var args = new Expression[]
        {
            new Literal(new Vector2(1, 2)),
            new Literal(Matrix.M23(4, 5, 6, 7, 8, 9)),
            new Literal(Sets.Reals.Value),
            new Literal(new Sequence(10, 11, 12)),
        };
        var eval = Util.CreateEvaluator<T>();
        var expr = new FunctionCall(SeqFunction.Value, args);
        // when
        var result = eval.Eval(expr, null);
        // then
        Assert.IsTrue(result.IsSequence(null));
        var s = result.ToSequence();
        Assert.That(s.Count, Is.EqualTo(4));
        Assert.That(s[0], Is.TypeOf<Vector2>());
        Assert.That(s[1], Is.TypeOf<Matrix>());
        Assert.That(s[2], Is.InstanceOf<ISet>());
        Assert.That(s[2], Is.TypeOf<Reals>());
        Assert.That(s[3], Is.TypeOf<Sequence>());
    }
}
