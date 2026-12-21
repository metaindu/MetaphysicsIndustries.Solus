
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
using System.Linq;
using MetaphysicsIndustries.Solus.Exceptions;
using MetaphysicsIndustries.Solus.Sets;

namespace MetaphysicsIndustries.Solus.Values
{
    public readonly struct Vector : IVector
    {
        public Vector(IMathObject[] components)
        {
            for (var i = 0; i < components.Length; i++)
                if (!components[i].GetMathType().IsSubsetOf(Reals.Value))
                    throw new TypeException("All components must be reals");
            // TODO: don't clone here
            _components = (IMathObject[])components.Clone();
            ComponentType = Reals.Value;
        }

        public Vector(float[] components)
            : this(components.ToMathObjects())
        {
        }

        public static IVector FromComponents(float[] components)
        {
            if (components == null)
                throw new ArgumentNullException(nameof(components));
            // Try to use the special-purpose structs
            if (components.Length == 2)
                return new Vector2(components[0], components[1]);
            if (components.Length == 3)
                return new Vector3(components[0], components[1],
                    components[2]);
            return new Vector(components);
        }

        public static Vector Zero(int length) =>
            new Vector(new float[length]);

        private readonly IMathObject[] _components;
        public IMathObject this[int index] => _components[index];
        public int Length => _components.Length;
        public IMathObject GetComponent(int index) => _components[index];

        public ISet ComponentType { get; }

        public bool? IsScalar(SolusEnvironment env) => false;
        public bool? IsBoolean(SolusEnvironment env) => false;
        public bool? IsVector(SolusEnvironment env) => true;
        public bool? IsMatrix(SolusEnvironment env) => false;
        public int? GetTensorRank(SolusEnvironment env) => 1;
        public bool? IsString(SolusEnvironment env) => false;

        public int? GetDimension(SolusEnvironment env, int index)
        {
            if (index < 0) return null;
            if (index > 0) return null;
            return Length;
        }

        public int[] GetDimensions(SolusEnvironment env) => new[] { Length };
        public int? GetVectorLength(SolusEnvironment env) => Length;
        public bool? IsInterval(SolusEnvironment env) => false;
        public bool? IsFunction(SolusEnvironment env) => false;
        public bool? IsExpression(SolusEnvironment env) => false;
        public bool? IsSet(SolusEnvironment env) => false;
        public bool? IsSequence(SolusEnvironment env) => false;

        public bool IsConcrete => true;
        public string DocString => "";

        public override string ToString()
        {
            var inner = string.Join(", ",
                _components.Select(c => c.ToString()));
            return $"[{inner}]";
        }

        public override int GetHashCode()
        {
            int hash = 1009;
            foreach (var v in _components)
                hash = hash * 2003 + v.GetHashCode();
            return hash;
        }

        public override bool Equals(object obj)
        {
            if (!(obj is IVector v))
                return false;
            return Equals(this, v);
        }

        public static bool Equals(IVector a, IVector b)
        {

            if (a.Length != b.Length)
                return false;
            for (var i = 0; i < a.Length; i++)
                if (a[i].ToFloat() != b[i].ToFloat())
                    return false;
            return true;
        }
    }

    public static class VectorHelper
    {
        public static void FillArray(this IVector v, params float[] values)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));
            if (v.Length > values.Length)
                throw new ArgumentException("Array length must be equal to vector length");
            for (var i = 0; i < values.Length; i++)
                values[i] = v[i].ToNumber().Value;
        }
    }
}
