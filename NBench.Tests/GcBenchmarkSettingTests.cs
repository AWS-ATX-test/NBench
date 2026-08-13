// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using NBench.Metrics.GarbageCollection;
using NBench.Sdk;
using Xunit;

namespace NBench.Tests
{
    public class GcBenchmarkSettingTests
    {
        private static GcBenchmarkSetting CreateSetting(
            GcMetric metric = GcMetric.TotalCollections,
            GcGeneration generation = GcGeneration.Gen0,
            AssertionType assertionType = AssertionType.Total,
            MustBe condition = MustBe.GreaterThan,
            double value = 10.0)
        {
            var assertion = new Assertion(condition, value, null);
            return new GcBenchmarkSetting(metric, generation, assertionType, assertion);
        }

        // ScenarioId: SCN-1f172690
        [Fact]
        public void Equals_IBenchmarkSetting_HappyPath()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var sut = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);
            var other = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);

            bool result = sut.Equals((IBenchmarkSetting)other);

            Assert.True(result);
            Assert.Equal(sut.Metric, other.Metric);
        }

        [Fact]
        public void Equals_IBenchmarkSetting_WhenDifferentMetric_ReturnsFalse()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var sut = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);
            var other = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen1, AssertionType.Total, assertion);

            bool result = sut.Equals((IBenchmarkSetting)other);

            Assert.False(result);
            Assert.NotEqual(sut.Generation, other.Generation);
        }

        [Fact]
        public void Equals_IBenchmarkSetting_WhenNotGcBenchmarkSetting_ReturnsFalse()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var sut = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);
            var mockOther = new Moq.Mock<IBenchmarkSetting>();

            bool result = sut.Equals(mockOther.Object);

            Assert.False(result);
            Assert.Equal(GcMetric.TotalCollections, sut.Metric);
        }

        // ScenarioId: SCN-949179fa
        [Fact]
        public void Equals_Object_HappyPath()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var sut = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);
            object other = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);

            bool result = sut.Equals(other);

            Assert.True(result);
            Assert.Equal(GcGeneration.Gen0, sut.Generation);
        }

        [Fact]
        public void Equals_Object_WhenNull_ReturnsFalse()
        {
            var sut = CreateSetting();

            bool result = sut.Equals((object)null);

            Assert.False(result);
            Assert.Equal(GcMetric.TotalCollections, sut.Metric);
        }

        [Fact]
        public void Equals_Object_WhenSelf_ReturnsTrue()
        {
            var sut = CreateSetting();

            bool result = sut.Equals((object)sut);

            Assert.True(result);
            Assert.Equal(GcGeneration.Gen0, sut.Generation);
        }

        [Fact]
        public void Equals_Object_WhenDifferentType_ReturnsFalse()
        {
            var sut = CreateSetting();

            bool result = sut.Equals("not a GcBenchmarkSetting");

            Assert.False(result);
            Assert.NotNull(sut.Assertion);
        }

        // ScenarioId: SCN-0be68953
        [Fact]
        public void GetHashCode_HappyPath()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var sut = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);
            var other = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);

            int hash1 = sut.GetHashCode();
            int hash2 = other.GetHashCode();

            Assert.Equal(hash1, hash2);
            Assert.NotEqual(0, hash1);
        }

        [Fact]
        public void GetHashCode_DifferentGenerations_ReturnsDifferentHash()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var sut1 = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);
            var sut2 = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen1, AssertionType.Total, assertion);

            int hash1 = sut1.GetHashCode();
            int hash2 = sut2.GetHashCode();

            Assert.NotEqual(hash1, hash2);
        }

        // ScenarioId: SCN-fca46ef3
        [Fact]
        public void Equals_HappyPath()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var sut = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);
            var other = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);

            // Test via == operator
            bool result = (sut == other);

            Assert.True(result);
            Assert.Equal(sut.Generation, other.Generation);
        }

        [Fact]
        public void Equals_DifferentAssertionType_ReturnsFalse()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var sut = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);
            var other = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Throughput, assertion);

            bool result = sut.Equals(other);

            Assert.False(result);
            Assert.NotEqual(sut.AssertionType, other.AssertionType);
        }

        [Fact]
        public void Constructor_SetsPropertiesCorrectly()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var sut = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen1, AssertionType.Throughput, assertion);

            Assert.Equal(GcMetric.TotalCollections, sut.Metric);
            Assert.Equal(GcGeneration.Gen1, sut.Generation);
            Assert.Equal(AssertionType.Throughput, sut.AssertionType);
            Assert.Same(assertion, sut.Assertion);
            Assert.NotNull(sut.GcMetricName);
        }

        [Fact]
        public void OperatorNotEquals_ReturnsTrue_WhenDifferent()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var sut = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);
            var other = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen1, AssertionType.Total, assertion);

            bool result = (sut != other);

            Assert.True(result);
            Assert.NotEqual(sut.Generation, other.Generation);
        }

        [Fact]
        public void MetricName_ReturnsSameAsGcMetricName()
        {
            var assertion = new Assertion(MustBe.GreaterThan, 10.0, null);
            var sut = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);

            Assert.Equal(sut.GcMetricName, sut.MetricName);
            Assert.Equal(GcMetric.TotalCollections, sut.GcMetricName.Metric);
        }
    }
}
