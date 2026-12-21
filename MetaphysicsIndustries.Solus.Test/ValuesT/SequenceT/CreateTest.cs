
/*
 *  MetaphysicsIndustries.Solus
 *  Copyright (C) 2006-2026 Metaphysics Industries, Inc., Richard Sartor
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
using MetaphysicsIndustries.Solus.Values;
using NUnit.Framework;

namespace MetaphysicsIndustries.Solus.Test.ValuesT.SequenceT;

[TestFixture]
public class CreateTest
{
    [Test]
    public void CreateEmpty()
    {
        // when
        var s = new Sequence();
        // then
        Assert.That(s.Count, Is.EqualTo(0));
    }

    [Test]
    public void CreateWithEmptyMathObjectArray()
    {
        // when
        var s = new Sequence(Array.Empty<IMathObject>());
        // then
        Assert.That(s.Count, Is.EqualTo(0));
    }

    [Test]
    public void CreateWithEmptyFloatArray()
    {
        // when
        var s = new Sequence(Array.Empty<float>());
        // then
        Assert.That(s.Count, Is.EqualTo(0));
    }

    [Test]
    public void CreateWithMathObjectArray()
    {
        // when
        var s = new Sequence(new IMathObject[]
        {
            new Number(1),
            Vector2.Zero,
            Matrix.Identity3
        });
        // then
        Assert.That(s.Count, Is.EqualTo(3));
        Assert.That(s[0], Is.TypeOf<Number>());
        Assert.That(s[1], Is.TypeOf<Vector2>());
        Assert.That(s[2], Is.TypeOf<Matrix>());
    }

    [Test]
    public void CreateWithFloatArray()
    {
        // when
        var s = new Sequence(new float[] { 1, 2, 3, 4.5f });
        // then
        Assert.That(s.Count, Is.EqualTo(4));
        Assert.That(s[0], Is.TypeOf<Number>());
        Assert.That(s[0].ToNumber().Value, Is.EqualTo(1));
        Assert.That(s[1], Is.TypeOf<Number>());
        Assert.That(s[1].ToNumber().Value, Is.EqualTo(2));
        Assert.That(s[2], Is.TypeOf<Number>());
        Assert.That(s[2].ToNumber().Value, Is.EqualTo(3));
        Assert.That(s[3], Is.TypeOf<Number>());
        Assert.That(s[3].ToNumber().Value, Is.EqualTo(4.5f));
    }

    [Test]
    public void CreateWithMathObjectParamsArray()
    {
        // when
        var s = new Sequence(
            new Number(1),
            Vector2.Zero,
            Matrix.Identity3
        );
        // then
        Assert.That(s.Count, Is.EqualTo(3));
        Assert.That(s[0], Is.TypeOf<Number>());
        Assert.That(s[1], Is.TypeOf<Vector2>());
        Assert.That(s[2], Is.TypeOf<Matrix>());
    }

    [Test]
    public void CreateWithFloatParamsArray()
    {
        // when
        var s = new Sequence(1, 2, 3, 4.5f);
        // then
        Assert.That(s.Count, Is.EqualTo(4));
        Assert.That(s[0], Is.TypeOf<Number>());
        Assert.That(s[0].ToNumber().Value, Is.EqualTo(1));
        Assert.That(s[1], Is.TypeOf<Number>());
        Assert.That(s[1].ToNumber().Value, Is.EqualTo(2));
        Assert.That(s[2], Is.TypeOf<Number>());
        Assert.That(s[2].ToNumber().Value, Is.EqualTo(3));
        Assert.That(s[3], Is.TypeOf<Number>());
        Assert.That(s[3].ToNumber().Value, Is.EqualTo(4.5f));
    }
}
