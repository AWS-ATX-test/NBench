// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using Xunit;
using NBench.Sdk;

namespace NBench.Tests
{
    public class EmptyAssertionTests
    {
        // ScenarioId: SCN-a5174138
        [Fact]
        public void ToString_HappyPath()
        {
            var sut = new EmptyAssertion();
            var result = sut.ToString();
            Assert.NotNull(result);
            Assert.Equal("measured only", result);
        }

        [Fact]
        public void EmptyAssertion_HasExpectedCondition()
        {
            var sut = new EmptyAssertion();
            Assert.Equal(MustBe.Between, sut.Condition);
            Assert.Equal(double.MinValue, sut.Value);
        }

        [Fact]
        public void EmptyAssertion_MaxValueIsDoubleMaxValue()
        {
            var sut = new EmptyAssertion();
            Assert.True(sut.MaxValue.HasValue);
            Assert.Equal(double.MaxValue, sut.MaxValue!.Value);
        }
    }

    public class AssertionTests
    {
        // ScenarioId: SCN-383c3e6c
        [Fact]
        public void Test_HappyPath()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var result = assertion.Test(15.0);
            Assert.True(result);
            Assert.False(assertion.Test(5.0));
        }

        // ScenarioId: SCN-4d0c034e
        [Fact]
        public void Test_SwitchCondition_Default_Unmatched()
        {
            // ExactlyEqualTo is the default case in the switch
            var assertion = new Assertion(MustBe.ExactlyEqualTo, 42.0, null);
            var result = assertion.Test(42.0);
            Assert.True(result);
            var resultFalse = assertion.Test(43.0);
            Assert.False(resultFalse);
        }

        [Fact]
        public void Test_Between_ReturnsTrue_WhenInRange()
        {
            var assertion = new Assertion(MustBe.Between, 5.0, 15.0);
            Assert.True(assertion.Test(10.0));
            Assert.True(assertion.Test(5.0));
            Assert.True(assertion.Test(15.0));
        }

        [Fact]
        public void Test_Between_ReturnsFalse_WhenOutOfRange()
        {
            var assertion = new Assertion(MustBe.Between, 5.0, 15.0);
            Assert.False(assertion.Test(4.9));
            Assert.False(assertion.Test(15.1));
        }

        [Fact]
        public void Test_LessThan_ReturnsExpected()
        {
            var assertion = new Assertion(MustBe.LessThan, 10.0, null);
            Assert.True(assertion.Test(9.9));
            Assert.False(assertion.Test(10.0));
        }

        [Fact]
        public void Test_LessThanOrEqualTo_ReturnsExpected()
        {
            var assertion = new Assertion(MustBe.LessThanOrEqualTo, 10.0, null);
            Assert.True(assertion.Test(10.0));
            Assert.False(assertion.Test(10.1));
        }

        [Fact]
        public void Test_GreaterThanOrEqualTo_ReturnsExpected()
        {
            var assertion = new Assertion(MustBe.GreaterThanOrEqualTo, 10.0, null);
            Assert.True(assertion.Test(10.0));
            Assert.False(assertion.Test(9.9));
        }

        // ScenarioId: SCN-56b3efbd
        [Fact]
        public void Equals_HappyPath()
        {
            var a1 = new Assertion(MustBe.GreaterThan, 5.0, null);
            var a2 = new Assertion(MustBe.GreaterThan, 5.0, null);
            Assert.True(a1.Equals(a2));
            Assert.Equal(a1, a2);
        }

        // ScenarioId: SCN-fd1f81aa
        [Fact]
        public void Equals_DefensiveGuards()
        {
            var a1 = new Assertion(MustBe.GreaterThan, 5.0, null);

            // ReferenceEquals(null, obj) returns false
            Assert.False(a1.Equals(null));

            // ReferenceEquals(this, obj) returns true
            Assert.True(a1.Equals(a1));
        }

        [Fact]
        public void Equals_DifferentType_ReturnsFalse()
        {
            var a1 = new Assertion(MustBe.GreaterThan, 5.0, null);
            Assert.False(a1.Equals("some string"));
            Assert.False(a1.Equals(42));
        }

        // ScenarioId: SCN-2600658d
        [Fact]
        public void MustBeToString_HappyPath()
        {
            var result = Assertion.MustBeToString(MustBe.GreaterThan);
            Assert.NotNull(result);
            Assert.Equal("must be greater than", result);
        }

        // ScenarioId: SCN-b87003b3
        [Fact]
        public void MustBeToString_SwitchCondition_Default_Unmatched()
        {
            // Cast an out-of-range value to MustBe to force the default case
            var result = Assertion.MustBeToString((MustBe)999);
            Assert.NotNull(result);
            Assert.Equal("(unspecified)", result);
        }

        [Fact]
        public void MustBeToString_Between_ReturnsCorrectString()
        {
            Assert.Equal("must be between", Assertion.MustBeToString(MustBe.Between));
        }

        [Fact]
        public void MustBeToString_ExactlyEqualTo_ReturnsCorrectString()
        {
            Assert.Equal("must be exactly", Assertion.MustBeToString(MustBe.ExactlyEqualTo));
        }

        [Fact]
        public void MustBeToString_LessThan_ReturnsCorrectString()
        {
            Assert.Equal("must be less than", Assertion.MustBeToString(MustBe.LessThan));
        }

        [Fact]
        public void MustBeToString_LessThanOrEqualTo_ReturnsCorrectString()
        {
            Assert.Equal("must be less than or equal to", Assertion.MustBeToString(MustBe.LessThanOrEqualTo));
        }

        [Fact]
        public void MustBeToString_GreaterThanOrEqualTo_ReturnsCorrectString()
        {
            Assert.Equal("must be greater than or equal to", Assertion.MustBeToString(MustBe.GreaterThanOrEqualTo));
        }

        // ScenarioId: SCN-7e2515b0
        [Fact]
        public void ToString_HappyPath()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 5.0, null);
            var result = assertion.ToString();
            Assert.NotNull(result);
            Assert.Contains("must be greater than", result);
            Assert.Contains("5", result);
        }

        // ScenarioId: SCN-614e69c5
        [Fact]
        public void ToString_If_Condition_MustBe_Between_True()
        {
            // Condition != MustBe.Between is TRUE (e.g. GreaterThan)
            var assertion = new Assertion(MustBe.GreaterThan, 5.0, null);
            var result = assertion.ToString();
            Assert.NotNull(result);
            Assert.Contains("must be greater than", result);
            // Should NOT contain "and" (which is added in the Between branch)
            Assert.DoesNotContain("and", result);
        }

        // ScenarioId: SCN-6b7bacd6
        [Fact]
        public void ToString_If_Condition_MustBe_Between_False()
        {
            // Condition != MustBe.Between is FALSE (i.e. Condition == Between)
            var assertion = new Assertion(MustBe.Between, 5.0, 15.0);
            var result = assertion.ToString();
            Assert.NotNull(result);
            Assert.Contains("must be between", result);
            Assert.Contains("and", result);
            Assert.Contains("15", result);
        }

        // ScenarioId: SCN-acad2765
        [Fact]
        public void GetHashCode_HappyPath()
        {
            var a1 = new Assertion(MustBe.GreaterThan, 5.0, null);
            var a2 = new Assertion(MustBe.GreaterThan, 5.0, null);
            var h1 = a1.GetHashCode();
            var h2 = a2.GetHashCode();
            Assert.Equal(h1, h2);
            // also verify it's deterministic
            Assert.Equal(h1, a1.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentValues_ProduceDifferentHashes()
        {
            var a1 = new Assertion(MustBe.GreaterThan, 5.0, null);
            var a2 = new Assertion(MustBe.LessThan, 5.0, null);
            Assert.NotEqual(a1.GetHashCode(), a2.GetHashCode());
        }

        [Fact]
        public void OperatorEquals_WorksCorrectly()
        {
            var a1 = new Assertion(MustBe.GreaterThan, 5.0, null);
            var a2 = new Assertion(MustBe.GreaterThan, 5.0, null);
            var a3 = new Assertion(MustBe.LessThan, 5.0, null);
            Assert.True(a1 == a2);
            Assert.False(a1 == a3);
        }

        [Fact]
        public void OperatorNotEquals_WorksCorrectly()
        {
            var a1 = new Assertion(MustBe.GreaterThan, 5.0, null);
            var a3 = new Assertion(MustBe.LessThan, 5.0, null);
            Assert.True(a1 != a3);
        }
    }
}
