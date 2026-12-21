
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
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Solus.Values;

public readonly struct Sequence : IMathObject, IEquatable<Sequence>
{
    public readonly List<IMathObject> Values = new();

    public Sequence()
    {
    }

    public Sequence(params IMathObject[] values)
    {
        Values.AddRange(values);
    }

    public Sequence(params float[] values)
    {
        foreach (var v in values)
            Values.Add(new Number(v));
    }

    public IMathObject this[int index] => Values[index];
    public IMathObject GetElement(int index) => Values[index];
    public int Count => Values.Count;

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append("seq(");
        bool first = true;
        foreach (var v in Values)
        {
            if (!first)
                sb.Append(", ");
            first = false;
            sb.Append(v);
        }

        sb.Append(")");
        return sb.ToString();
    }

    public override bool Equals(object obj)
    {
        if (obj is Sequence seq)
            return Equals(seq);
        return base.Equals(obj);
    }

    public bool Equals(Sequence other)
    {
        if (Values.Count != other.Values.Count)
            return false;
        for (int i = 0; i < Values.Count; i++)
            if (!Equals(Values[i], other.Values[i]))
                return false;
        return true;
    }

    public override int GetHashCode()
    {
        return (Values != null ? Values.GetHashCode() : 0);
    }

    public static bool operator ==(Sequence left, Sequence right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Sequence left, Sequence right)
    {
        return !left.Equals(right);
    }

    public bool? IsScalar(SolusEnvironment env) => false;
    public bool? IsBoolean(SolusEnvironment env) => false;
    public bool? IsVector(SolusEnvironment env) => false;
    public bool? IsMatrix(SolusEnvironment env) => false;
    public int? GetTensorRank(SolusEnvironment env) => null;
    public bool? IsString(SolusEnvironment env) => false;
    public int? GetDimension(SolusEnvironment env, int index) => null;
    public int[] GetDimensions(SolusEnvironment env) => null;
    public int? GetVectorLength(SolusEnvironment env) => null;

    public bool? IsInterval(SolusEnvironment env) => false;
    public bool? IsFunction(SolusEnvironment env) => false;
    public bool? IsExpression(SolusEnvironment env) => false;
    public bool? IsSet(SolusEnvironment env) => false;
    public bool? IsSequence(SolusEnvironment env) => true;

    public bool IsConcrete => true;
    public string DocString => "An orderly sequence of objects";
}
