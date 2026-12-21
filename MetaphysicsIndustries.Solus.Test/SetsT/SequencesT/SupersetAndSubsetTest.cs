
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

using MetaphysicsIndustries.Solus.Sets;
using NUnit.Framework;

namespace MetaphysicsIndustries.Solus.Test.SetsT.SequencesT
{
    [TestFixture]
    public class SupersetAndSubsetTest
    {
        [Test]
        public void TestSequencesIsNotSupersetOfMathObjects()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(MathObjects.Value));
        }

        [Test]
        public void TestSequencesIsSubsetOfMathObjects()
        {
            // expect
            Assert.True(Sequences.Value.IsSubsetOf(MathObjects.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfSets()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(Sets.Sets.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfSets()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(Sets.Sets.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfAllFunctions()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(AllFunctions.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfAllFunctions()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(AllFunctions.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfFunctions()
        {
            // expect
            Assert.False(
                Sequences.Value.IsSupersetOf(Sets.Functions.RealsToReals));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfFunctions()
        {
            // expect
            Assert.False(
                Sequences.Value.IsSubsetOf(Sets.Functions.RealsToReals));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfVariadicFunctions()
        {
            // expect
            Assert.False(
                Sequences.Value.IsSupersetOf(VariadicFunctions.RealsToReals));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfVariadicFunctions()
        {
            // expect
            Assert.False(
                Sequences.Value.IsSubsetOf(VariadicFunctions.RealsToReals));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfTensors()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(Tensors.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfTensors()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(Tensors.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfAllVectors()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(AllVectors.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfAllVectors()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(AllVectors.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfVectors()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(Vectors.R2));
            Assert.False(Sequences.Value.IsSupersetOf(Vectors.R3));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfVectors()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(Vectors.R2));
            Assert.False(Sequences.Value.IsSubsetOf(Vectors.R3));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfAllMatrices()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(AllMatrices.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfAllMatrices()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(AllMatrices.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfMatrices()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(Matrices.M2x2));
            Assert.False(Sequences.Value.IsSupersetOf(Matrices.M3x3));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfMatrices()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(Matrices.M2x2));
            Assert.False(Sequences.Value.IsSubsetOf(Matrices.M3x3));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfReals()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(Reals.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfReals()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(Reals.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfStrings()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(Strings.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfStrings()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(Strings.Value));
        }

        [Test]
        public void TestSequencesIsSupersetOfSelf()
        {
            // expect
            Assert.True(Sequences.Value.IsSupersetOf(Sequences.Value));
        }

        [Test]
        public void TestSequencesIsSubsetOfSelf()
        {
            // expect
            Assert.True(Sequences.Value.IsSubsetOf(Sequences.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfBooleans()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(Booleans.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfBooleans()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(Booleans.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfExpressions()
        {
            // expect
            Assert.False(
                Sequences.Value.IsSupersetOf(Sets.Expressions.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfExpressions()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(Sets.Expressions.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfLiterals()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(Literals.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfLiterals()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(Literals.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfComponentAccesses()
        {
            // expect
            Assert.False(
                Sequences.Value.IsSupersetOf(ComponentAccesses.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfComponentAccesses()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(ComponentAccesses.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfFunctionCalls()
        {
            // expect
            Assert.False(Sequences.Value.IsSupersetOf(FunctionCalls.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfFunctionCalls()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(FunctionCalls.Value));
        }

        // [Test]
        // public void TestSequencesIsNotSupersetOfSequenceExpressions()
        // {
        //     // expect
        //     Assert.False(
        //         Sequences.Value.IsSupersetOf(SequenceExpressions.Value));
        // }

        // [Test]
        // public void TestSequencesIsNotSubsetOfSequenceExpressions()
        // {
        //     // expect
        //     Assert.False(
        //         Sequences.Value.IsSubsetOf(SequenceExpressions.Value));
        // }

        [Test]
        public void TestSequencesIsNotSupersetOfTensorExpressions()
        {
            // expect
            Assert.False(
                Sequences.Value.IsSupersetOf(TensorExpressions.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfTensorExpressions()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(TensorExpressions.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfMatrixExpressions()
        {
            // expect
            Assert.False(
                Sequences.Value.IsSupersetOf(MatrixExpressions.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfMatrixExpressions()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(MatrixExpressions.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfVectorExpressions()
        {
            // expect
            Assert.False(
                Sequences.Value.IsSupersetOf(VectorExpressions.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfVectorExpressions()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(VectorExpressions.Value));
        }

        [Test]
        public void TestSequencesIsNotSupersetOfVariableAccesses()
        {
            // expect
            Assert.False(
                Sequences.Value.IsSupersetOf(VariableAccesses.Value));
        }

        [Test]
        public void TestSequencesIsNotSubsetOfVariableAccesses()
        {
            // expect
            Assert.False(Sequences.Value.IsSubsetOf(VariableAccesses.Value));
        }
    }
}
