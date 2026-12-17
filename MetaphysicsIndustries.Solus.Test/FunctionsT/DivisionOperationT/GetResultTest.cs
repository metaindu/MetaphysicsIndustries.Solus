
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

using MetaphysicsIndustries.Solus.Exceptions;
using MetaphysicsIndustries.Solus.Functions;
using MetaphysicsIndustries.Solus.Sets;
using NUnit.Framework;

namespace MetaphysicsIndustries.Solus.Test.FunctionsT.DivisionOperationT
{
    [TestFixture]
    public class GetResultTest
    {
        public static Function Value = DivisionOperation.Value;
        [Test]
        public void ResultIsScalar()
        {
            // given
            var args = new ISet[] { Reals.Value, Reals.Value };
            // when
            var result = Value.GetResultType(null, args);
            // then
            Assert.That(result, Is.SameAs(Reals.Value));
        }
        [Test]
        public void ScalarByVectorThrows()
        {
            // given
            var args = new ISet[] { Reals.Value, Vectors.R2 };
            // expect
            var ex = Assert.Throws<TypeException>(
                () => Value.GetResultType(null, args));
            // and
            Assert.That(
                ex.Message,
                Is.EqualTo("Cannot divide scalar by vector: b"));
        }

        [Test]
        public void ScalarBySquareMatrixReturnsMatrix1()
        {
            // given
            var args = new ISet[]
            {
                Reals.Value,
                Matrices.M2x2,
            };
            // expect
            Assert.That(Value.GetResultType(null, args), Is.SameAs(Matrices.M2x2));
        }

        [Test]
        public void ScalarBySquareMatrixReturnsMatrix2()
        {
            // given
            var args = new ISet[]
            {
                Reals.Value,
                Matrices.M3x3,
            };
            // expect
            Assert.That(Value.GetResultType(null, args), Is.SameAs(Matrices.M3x3));
        }

        [Test]
        public void ScalarByNonSquareMatrixThrows()
        {
            // given
            var args = new ISet[]
            {
                Reals.Value,
                Matrices.M2x3
            };
            // expect
            var ex = Assert.Throws<TypeException>(
                () => Value.GetResultType(null, args));
            // and
            Assert.That(ex.Message, Is.EqualTo("Matrix in the divisor must be square: b"));
        }

        [Test]
        public void VectorByScalarReturnsVector()
        {
            // given
            var args = new ISet[]
            {
                Vectors.R2,
                Reals.Value,
            };
            // expect
            Assert.That(Value.GetResultType(null, args), Is.SameAs(Vectors.R2));
        }

        [Test]
        public void VectorByVectorThrows()
        {
            // given
            var args = new ISet[] { Vectors.R2, Vectors.R2 };
            // expect
            var ex = Assert.Throws<TypeException>(
                () => Value.GetResultType(null, args));
            // and
            Assert.That(
                ex.Message,
                Is.EqualTo("Cannot divide vector by vector: b"));
        }

        [Test]
        public void VectorByMatrixThrows()
        {
            // given
            var args = new ISet[]
            {
                Vectors.R2,
                Matrices.M2x2,
            };
            // expect
            var ex = Assert.Throws<TypeException>(
                () => Value.GetResultType(null, args));
            // and
            Assert.That(
                ex.Message,
                Is.EqualTo("Cannot divide vector by matrix: b"));
        }

        [Test]
        public void MatrixByScalarReturnsMatrix1()
        {
            // given
            var args = new ISet[]
            {
                Matrices.M2x2,
                Reals.Value,
            };
            // expect
            Assert.That(Value.GetResultType(null, args), Is.SameAs(Matrices.M2x2));
        }

        [Test]
        public void MatrixByScalarReturnsMatrix2()
        {
            // given
            var args = new ISet[]
            {
                Matrices.M3x4,
                Reals.Value,
            };
            // expect
            Assert.That(Value.GetResultType(null, args), Is.SameAs(Matrices.M3x4));
        }

        [Test]
        public void MatrixByVectorThrows()
        {
            // given
            var args = new ISet[] { Matrices.M2x2, Vectors.R2 };
            // expect
            var ex = Assert.Throws<TypeException>(
                () => Value.GetResultType(null, args));
            // and
            Assert.That(
                ex.Message,
                Is.EqualTo("Cannot divide matrix by vector: b"));
        }

        [Test]
        public void MatrixByMatchingSquareMatrixReturnsMatrix1()
        {
            // given
            var args = new ISet[] { Matrices.M2x2, Matrices.M2x2 };
            // expect
            Assert.That(Value.GetResultType(null, args), Is.SameAs(Matrices.M2x2));
        }

        [Test]
        public void MatrixByMatchingSquareMatrixReturnsMatrix2()
        {
            // given
            var args = new ISet[] { Matrices.M2x3, Matrices.M3x3 };
            // expect
            Assert.That(Value.GetResultType(null, args), Is.SameAs(Matrices.M2x3));
        }

        [Test]
        public void MatrixByNonMatchingSquareMatrixThrows1()
        {
            // given
            var args = new ISet[]
            {
                Matrices.M2x2,
                Matrices.M3x3,
            };
            // expect
            var ex = Assert.Throws<TypeException>(
                () => Value.GetResultType(null, args));
            // and
            Assert.That(
                ex.Message,
                Is.EqualTo(
                    "Matrix dimensions do not match for multiplication: b"));
        }

        [Test]
        public void MatrixByNonMatchingSquareMatrixThrows2()
        {
            // given
            var args = new ISet[]
            {
                Matrices.M2x3,
                Matrices.M2x2,
            };
            // expect
            var ex = Assert.Throws<TypeException>(
                () => Value.GetResultType(null, args));
            // and
            Assert.That(
                ex.Message,
                Is.EqualTo(
                    "Matrix dimensions do not match for multiplication: b"));
        }

        [Test]
        public void MatrixByNonSquareMatrixThrows()
        {
            // given
            var args = new ISet[]
            {
                Matrices.M2x2,
                Matrices.M2x3,
            };
            // expect
            var ex = Assert.Throws<TypeException>(
                () => Value.GetResultType(null, args));
            // and
            Assert.That(
                ex.Message,
                Is.EqualTo("Matrix in the divisor must be square: b"));
        }
    }
}
