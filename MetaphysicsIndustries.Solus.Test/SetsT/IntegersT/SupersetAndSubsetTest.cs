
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

namespace MetaphysicsIndustries.Solus.Test.SetsT.IntegersT;

[TestFixture]
public class SupersetAndSubsetTest
{
    [Test]
    public void TestIntegersIsNotSupersetOfMathObjects()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(MathObjects.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsSubsetOfMathObjects()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(MathObjects.Value),
            Is.True);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfSets()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(Sets.Sets.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfSets()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(Sets.Sets.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfAllFunctions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(AllFunctions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfAllFunctions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(AllFunctions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfFunctions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(Sets.Functions.RealsToReals),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfFunctions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(Sets.Functions.RealsToReals),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfVariadicFunctions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(
                VariadicFunctions.RealsToReals),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfVariadicFunctions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(
                VariadicFunctions.RealsToReals),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfTensors()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(Tensors.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfTensors()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(Tensors.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfAllMatrices()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(AllMatrices.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfAllMatrices()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(AllMatrices.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfAllVectors()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(AllVectors.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfAllVectors()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(AllVectors.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfVectors()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(Vectors.R2),
            Is.False);
        Assert.That(
            Integers.Value.IsSupersetOf(Vectors.R3),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfVectors()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(Vectors.R2),
            Is.False);
        Assert.That(
            Integers.Value.IsSubsetOf(Vectors.R3),
            Is.False);
    }

    [Test]
    public void TestIntegersIsSupersetOfSelf()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(Integers.Value),
            Is.True);
    }

    [Test]
    public void TestIntegersIsSubsetOfSelf()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(Integers.Value),
            Is.True);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfReals()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(Reals.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsSubsetOfReals()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(Reals.Value),
            Is.True);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfStrings()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(Strings.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfStrings()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(Strings.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfIntervals()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(Intervals.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfIntervals()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(Intervals.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfBooleans()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(Booleans.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfBooleans()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(Booleans.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfExpressions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(Sets.Expressions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfExpressions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(Sets.Expressions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfLiterals()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(Literals.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfLiterals()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(Literals.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfComponentAccesses()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(ComponentAccesses.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfComponentAccesses()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(ComponentAccesses.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfFunctionCalls()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(FunctionCalls.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfFunctionCalls()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(FunctionCalls.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfIntervalExpressions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(IntervalExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfIntervalExpressions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(IntervalExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfTensorExpressions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(TensorExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfTensorExpressions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(TensorExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfMatrixExpressions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(MatrixExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfMatrixExpressions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(MatrixExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfVectorExpressions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(VectorExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfVectorExpressions()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(VectorExpressions.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSupersetOfVariableAccesses()
    {
        // expect
        Assert.That(
            Integers.Value.IsSupersetOf(VariableAccesses.Value),
            Is.False);
    }

    [Test]
    public void TestIntegersIsNotSubsetOfVariableAccesses()
    {
        // expect
        Assert.That(
            Integers.Value.IsSubsetOf(VariableAccesses.Value),
            Is.False);
    }
}
