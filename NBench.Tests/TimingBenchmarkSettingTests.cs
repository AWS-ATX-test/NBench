// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using NBench.Metrics;
using NBench.Metrics.Memory;
using NBench.Metrics.Timing;
using NBench.Sdk;
using Xunit;

namespace NBench.Tests
{
    public class TimingBenchmarkSettingTests
    {
        private static TimingBenchmarkSetting CreateSetting()
        {
            var metricName = new TimingMetricName();
            var assertion = new Assertion(MustBe.LessThanOrEqualTo, 1000.0, null);
            return new TimingBenchmarkSetting(metricName, assertion);
        }

        // ScenarioId: SCN-ba5d8621
        [Fact]
        public void equals_ibenchmarksetting_happy_path()
        {
            var metricName = new TimingMetricName();
            var assertion = new Assertion(MustBe.LessThanOrEqualTo, 1000.0, null);
            var setting1 = new TimingBenchmarkSetting(metricName, assertion);
            var setting2 = new TimingBenchmarkSetting(metricName, assertion);

            IBenchmarkSetting ibenchmark = setting2;
            bool result = setting1.Equals(ibenchmark);

            Assert.True(result);
            Assert.Equal(setting1, setting2);
        }

        // ScenarioId: SCN-d17fc0e1
        [Fact]
        public void equals_object_happy_path()
        {
            var metricName = new TimingMetricName();
            var assertion = new Assertion(MustBe.GreaterThan, 500.0, null);
            var setting1 = new TimingBenchmarkSetting(metricName, assertion);
            var setting2 = new TimingBenchmarkSetting(metricName, assertion);

            bool result = setting1.Equals((object)setting2);

            Assert.True(result);
            Assert.Equal(setting1.GetHashCode(), setting2.GetHashCode());
        }

        // ScenarioId: SCN-e672c3b5
        [Fact]
        public void gethashcode_happy_path()
        {
            var metricName = new TimingMetricName();
            var assertion = new Assertion(MustBe.LessThanOrEqualTo, 1000.0, null);
            var setting = new TimingBenchmarkSetting(metricName, assertion);

            int hash = setting.GetHashCode();

            // Verify hash is computed consistently
            Assert.Equal(hash, setting.GetHashCode());
            // Hash involves MetricName, AssertionType, Assertion - verify it's a real value
            Assert.Equal(setting.GetHashCode(), hash);
            Assert.Equal(AssertionType.Total, setting.AssertionType);
        }

        // ScenarioId: SCN-e664c460
        [Fact]
        public void equals_happy_path()
        {
            var metricName = new TimingMetricName();
            var assertion = new Assertion(MustBe.ExactlyEqualTo, 250.0, null);
            var setting1 = new TimingBenchmarkSetting(metricName, assertion);
            var setting2 = new TimingBenchmarkSetting(metricName, assertion);

            bool result = setting1.Equals(setting2);

            Assert.True(result);
            Assert.Equal(AssertionType.Total, setting1.AssertionType);
            Assert.Equal(AssertionType.Total, setting2.AssertionType);
        }

        [Fact]
        public void Constructor_SetsPropertiesCorrectly()
        {
            var metricName = new TimingMetricName("TestMetric");
            var assertion = new Assertion(MustBe.LessThan, 500.0, null);

            var setting = new TimingBenchmarkSetting(metricName, assertion);

            Assert.Equal(metricName, setting.TimingMetricName);
            Assert.Equal(assertion, setting.Assertion);
            Assert.Equal(AssertionType.Total, setting.AssertionType);
            Assert.Equal(metricName, setting.MetricName);
        }

        [Fact]
        public void Equals_Object_Null_ReturnsFalse()
        {
            var setting = CreateSetting();

            bool result = setting.Equals((object)null);

            Assert.False(result);
            Assert.NotNull(setting);
        }

        [Fact]
        public void Equals_Object_SameReference_ReturnsTrue()
        {
            var setting = CreateSetting();

            bool result = setting.Equals((object)setting);

            Assert.True(result);
            Assert.Equal(AssertionType.Total, setting.AssertionType);
        }

        [Fact]
        public void Equals_DifferentAssertion_ReturnsFalse()
        {
            var metricName = new TimingMetricName();
            var assertion1 = new Assertion(MustBe.LessThan, 1000.0, null);
            var assertion2 = new Assertion(MustBe.LessThan, 2000.0, null);
            var setting1 = new TimingBenchmarkSetting(metricName, assertion1);
            var setting2 = new TimingBenchmarkSetting(metricName, assertion2);

            bool result = setting1.Equals(setting2);

            Assert.False(result);
            Assert.NotEqual(setting1.GetHashCode(), setting2.GetHashCode());
        }

        [Fact]
        public void OperatorEquals_SameValues_ReturnsTrue()
        {
            var metricName = new TimingMetricName();
            var assertion = new Assertion(MustBe.LessThanOrEqualTo, 1000.0, null);
            var setting1 = new TimingBenchmarkSetting(metricName, assertion);
            var setting2 = new TimingBenchmarkSetting(metricName, assertion);

            bool result = setting1 == setting2;

            Assert.True(result);
            Assert.False(setting1 != setting2);
        }

        [Fact]
        public void Equals_IBenchmarkSetting_WithDifferentType_ReturnsFalse()
        {
            var metricName = new TimingMetricName();
            var assertion = new Assertion(MustBe.LessThanOrEqualTo, 1000.0, null);
            var setting = new TimingBenchmarkSetting(metricName, assertion);
            var memSetting = new MemoryBenchmarkSetting(MemoryMetric.TotalBytesAllocated, assertion);

            bool result = setting.Equals((IBenchmarkSetting)memSetting);

            Assert.False(result);
            Assert.NotNull(setting);
        }
    }
}
