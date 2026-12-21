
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

using MetaphysicsIndustries.Solus.Values;
using NUnit.Framework;

namespace MetaphysicsIndustries.Solus.Test.ValuesT.SequenceT;

[TestFixture]
public class EqualsTest
{
    [Test]
    public void EmptySequencesAreEqual()
    {
        // given
        var a = new Sequence();
        var b = new Sequence();
        // expect
        Assert.That(b, Is.EqualTo(a));
    }
    [Test]
    public void EqualSequencesAreEqual()
    {
        // given
        var a = new Sequence(1,2,3);
        var b = new Sequence(1,2,3);
        // expect
        Assert.That(b, Is.EqualTo(a));
    }

    [Test]
    public void DifferentSequencesAreNotEqual()
    {
        // given
        var a = new Sequence(1,2,3);
        var b = new Sequence(1,2,3,4);
        // expect
        Assert.That(b, Is.Not.EqualTo(a));
    }
}
