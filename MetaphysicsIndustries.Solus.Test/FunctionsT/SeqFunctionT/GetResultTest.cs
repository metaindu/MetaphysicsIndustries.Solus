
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

using MetaphysicsIndustries.Solus.Functions;
using MetaphysicsIndustries.Solus.Sets;
using NUnit.Framework;

namespace MetaphysicsIndustries.Solus.Test.FunctionsT.SeqFunctionT;

[TestFixture]
public class GetResultTest
{
    [Test]
    public void ZeroArgsReturnsSequence()
    {
        // given
        var args = new ISet[] { };
        // when
        var value = SeqFunction.Value;
        var result = value.GetResultType(null, args);
        // then
        Assert.That(result, Is.SameAs(Sequences.Value));
    }

    [Test]
    public void OneArgReturnsSequence1()
    {
        // given
        var args = new ISet[] { Reals.Value };
        // when
        var value = SeqFunction.Value;
        var result = value.GetResultType(null, args);
        // then
        Assert.That(result, Is.SameAs(Sequences.Value));
    }

    [Test]
    public void OneArgReturnsSequence2()
    {
        // given
        var args = new ISet[] { AllVectors.Value };
        // when
        var value = SeqFunction.Value;
        var result = value.GetResultType(null, args);
        // then
        Assert.That(result, Is.SameAs(Sequences.Value));
    }

    [Test]
    public void OneArgReturnsSequence3()
    {
        // given
        var args = new ISet[] { Sets.Sets.Value };
        // when
        var value = SeqFunction.Value;
        var result = value.GetResultType(null, args);
        // then
        Assert.That(result, Is.SameAs(Sequences.Value));
    }

    [Test]
    public void OneArgReturnsSequence4()
    {
        // given
        var args = new ISet[] { Sequences.Value };
        // when
        var value = SeqFunction.Value;
        var result = value.GetResultType(null, args);
        // then
        Assert.That(result, Is.SameAs(Sequences.Value));
    }

    [Test]
    public void TwoArgsReturnsSequence()
    {
        // given
        var args = new ISet[] { Reals.Value, AllVectors.Value };
        // when
        var value = SeqFunction.Value;
        var result = value.GetResultType(null, args);
        // then
        Assert.That(result, Is.SameAs(Sequences.Value));
    }

    [Test]
    public void ThreeArgsReturnsSequence()
    {
        // given
        var args = new ISet[]
        {
            Reals.Value,
            AllVectors.Value,
            Sets.Sets.Value,
        };
        // when
        var value = SeqFunction.Value;
        var result = value.GetResultType(null, args);
        // then
        Assert.That(result, Is.SameAs(Sequences.Value));
    }

    [Test]
    public void ManyArgsReturnsSequence()
    {
        // given
        var args = new ISet[]
        {
            Reals.Value,
            Integers.Value,
            Sets.Sets.Value,
            AllVectors.Value,
            AllMatrices.Value,
            SquareMatrices.Value,
            Booleans.Value,
            Strings.Value,
            Intervals.Value,
            AllFunctions.Value,
        };
        // when
        var value = SeqFunction.Value;
        var result = value.GetResultType(null, args);
        // then
        Assert.That(result, Is.SameAs(Sequences.Value));
    }
}
