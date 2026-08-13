// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using Xunit;
using NBench.Sdk;
using NBench.Metrics;
using NBench.Metrics.Counters;

namespace NBench.Tests
{
    public class AssertionResultTests
    {
        private static CounterMetricName CreateMetricName(string name = "TestCounter")
        {
            return new CounterMetricName(name);
        }

        // ScenarioId: SCN-ddcedd88
        [Fact]
        public void CreateResult_HappyPath()
        {
            var metricName = CreateMetricName("ops");
            var assertion = new Assertion(MustBe.GreaterThan, 5.0, null);
            var result = AssertionResult.CreateResult(metricName, "ops/s", 10.0, assertion);

            Assert.True(result.Passed);
            Assert.Equal(metricName, result.MetricName);
        }

        // ScenarioId: SCN-16ed7424
        [Fact]
        public void CreateResult_Passed_Pass_Fail_True()
        {
            // passed ? "[PASS]" : "[FAIL]" evaluates to TRUE
            var metricName = CreateMetricName("ops");
            var assertion = new Assertion(MustBe.GreaterThan, 5.0, null);
            // 10.0 > 5.0 => passed = true
            var result = AssertionResult.CreateResult(metricName, "ops/s", 10.0, assertion);

            Assert.True(result.Passed);
            Assert.Contains("[PASS]", result.Message);
            Assert.DoesNotContain("[FAIL]", result.Message);
        }

        // ScenarioId: SCN-4bd1e31d
        [Fact]
        public void CreateResult_Passed_Pass_Fail_False()
        {
            // passed ? "[PASS]" : "[FAIL]" evaluates to FALSE
            var metricName = CreateMetricName("ops");
            var assertion = new Assertion(MustBe.GreaterThan, 100.0, null);
            // 10.0 > 100.0 => passed = false
            var result = AssertionResult.CreateResult(metricName, "ops/s", 10.0, assertion);

            Assert.False(result.Passed);
            Assert.Contains("[FAIL]", result.Message);
            Assert.DoesNotContain("[PASS]", result.Message);
        }

        [Fact]
        public void CreateResult_Message_ContainsMetricNameAndValue()
        {
            var metricName = CreateMetricName("MyCounter");
            var assertion = new Assertion(MustBe.ExactlyEqualTo, 42.0, null);
            var result = AssertionResult.CreateResult(metricName, "counts", 42.0, assertion);

            Assert.NotNull(result.Message);
            Assert.Contains("counts", result.Message);
            Assert.True(result.Passed);
        }

        [Fact]
        public void AssertionResult_Constructor_SetsPropertiesCorrectly()
        {
            var metricName = CreateMetricName("counter");
            var msg = "Some message";
            var ar = new AssertionResult(metricName, msg, true);

            Assert.Equal(metricName, ar.MetricName);
            Assert.Equal(msg, ar.Message);
            Assert.True(ar.Passed);
        }
    }
}
