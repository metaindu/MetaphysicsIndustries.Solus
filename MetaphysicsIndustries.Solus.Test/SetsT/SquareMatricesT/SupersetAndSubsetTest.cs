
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

using MetaphysicsIndustries.Solus.Sets;
using NUnit.Framework;

namespace MetaphysicsIndustries.Solus.Test.SetsT.SquareMatricesT;

[TestFixture]
public class SupersetAndSubsetTest
{
    [Test]
    public void TestSquareMatricesIsNotSupersetOfMathObjects()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(MathObjects.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsSubsetOfMathObjects()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(MathObjects.Value),
            Is.True);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfSets()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Sets.Sets.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfSets()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Sets.Sets.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfAllFunctions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(AllFunctions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfAllFunctions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(AllFunctions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfFunctions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Sets.Functions.RealsToReals),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfFunctions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Sets.Functions.RealsToReals),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfVariadicFunctions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(
                VariadicFunctions.RealsToReals),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfVariadicFunctions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(
                VariadicFunctions.RealsToReals),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfTensors()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Tensors.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsSubsetOfTensors()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Tensors.Value),
            Is.True);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfAllMatrices()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(AllMatrices.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsSubsetOfAllMatrices()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(AllMatrices.Value),
            Is.True);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfAllVectors()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(AllVectors.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfAllVectors()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(AllVectors.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfVectors()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Vectors.R2),
            Is.False);
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Vectors.R3),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfVectors()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Vectors.R2),
            Is.False);
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Vectors.R3),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsSupersetOfSelf()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(SquareMatrices.Value),
            Is.True);
    }

    [Test]
    public void TestSquareMatricesIsSubsetOfSelf()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(SquareMatrices.Value),
            Is.True);
    }

    [Test]
    public void TestSquareMatricesIsSupersetOfSomeMatrices()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Matrices.M2x2),
            Is.True);
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Matrices.M3x3),
            Is.True);
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Matrices.Get(5, 5)),
            Is.True);
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Matrices.Get(1000, 1000)),
            Is.True);
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Matrices.Get(1, 1)),
            Is.True);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfSomeMatrices()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Matrices.M2x3),
            Is.False);
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Matrices.M3x2),
            Is.False);
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Matrices.Get(5, 2)),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfMatrices()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Matrices.M2x2),
            Is.False);
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Matrices.M3x3),
            Is.False);
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Matrices.Get(5, 5)),
            Is.False);
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Matrices.Get(1000, 1000)),
            Is.False);
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Matrices.Get(1, 1)),
            Is.False);
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Matrices.M2x3),
            Is.False);
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Matrices.M3x2),
            Is.False);
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Matrices.Get(5, 2)),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfReals()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Reals.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfReals()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Reals.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfStrings()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Strings.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfStrings()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Strings.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfIntervals()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Intervals.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfIntervals()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Intervals.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfBooleans()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Booleans.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfBooleans()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Booleans.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfExpressions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Sets.Expressions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfExpressions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Sets.Expressions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfLiterals()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(Literals.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfLiterals()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(Literals.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfComponentAccesses()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(ComponentAccesses.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfComponentAccesses()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(ComponentAccesses.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfFunctionCalls()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(FunctionCalls.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfFunctionCalls()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(FunctionCalls.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfIntervalExpressions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(IntervalExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfIntervalExpressions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(IntervalExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfTensorExpressions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(TensorExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfTensorExpressions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(TensorExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfMatrixExpressions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(MatrixExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfMatrixExpressions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(MatrixExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfVectorExpressions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(VectorExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfVectorExpressions()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(VectorExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSupersetOfVariableAccesses()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSupersetOf(VariableAccesses.Value),
            Is.False);
    }

    [Test]
    public void TestSquareMatricesIsNotSubsetOfVariableAccesses()
    {
        // expect
        Assert.That(
            SquareMatrices.Value.IsSubsetOf(VariableAccesses.Value),
            Is.False);
    }
}
