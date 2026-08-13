// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using NBench.Metrics;
using NBench.Metrics.GarbageCollection;
using Xunit;

namespace NBench.Tests
{
    public class GcMetricNameTests
    {
        // ScenarioId: SCN-31b3cf67
        [Fact]
        public void ToString_HappyPath()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);

            string result = sut.ToString();

            Assert.NotNull(result);
            Assert.Contains("TotalCollections", result);
            Assert.Contains("Gen0", result);
        }

        [Fact]
        public void ToString_FormatsCorrectly()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen1);

            string result = sut.ToString();

            Assert.Equal("TotalCollections [Gen1]", result);
            Assert.NotEmpty(result);
        }

        // ScenarioId: SCN-28f1b28c
        [Fact]
        public void Equals_Object_HappyPath()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            object other = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);

            bool result = sut.Equals(other);

            Assert.True(result);
            Assert.Equal(GcMetric.TotalCollections, sut.Metric);
        }

        [Fact]
        public void Equals_Object_WhenNull_ReturnsFalse()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);

            bool result = sut.Equals((object)null);

            Assert.False(result);
            Assert.Equal(GcGeneration.Gen0, sut.Generation);
        }

        [Fact]
        public void Equals_Object_WhenSelf_ReturnsTrue()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);

            bool result = sut.Equals((object)sut);

            Assert.True(result);
            Assert.Equal(GcMetric.TotalCollections, sut.Metric);
        }

        [Fact]
        public void Equals_Object_WhenDifferentGeneration_ReturnsFalse()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            object other = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen1);

            bool result = sut.Equals(other);

            Assert.False(result);
            Assert.NotEqual(sut.Generation, ((GcMetricName)other).Generation);
        }

        [Fact]
        public void Equals_Object_WhenDifferentType_ReturnsFalse()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);

            bool result = sut.Equals("not a GcMetricName");

            Assert.False(result);
            Assert.NotNull(sut.ToString());
        }

        // ScenarioId: SCN-f6dd1684
        [Fact]
        public void GetHashCode_HappyPath()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            var other = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);

            int hash1 = sut.GetHashCode();
            int hash2 = other.GetHashCode();

            Assert.Equal(hash1, hash2);
        }

        [Fact]
        public void GetHashCode_DifferentGenerations_ReturnsDifferentHash()
        {
            var sut1 = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            var sut2 = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen2);

            int hash1 = sut1.GetHashCode();
            int hash2 = sut2.GetHashCode();

            Assert.NotEqual(hash1, hash2);
        }

        // ScenarioId: SCN-f7e87963
        [Fact]
        public void Equals_MetricName_HappyPath()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            MetricName other = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);

            bool result = sut.Equals(other);

            Assert.True(result);
            Assert.Equal(sut.Metric, ((GcMetricName)other).Metric);
        }

        [Fact]
        public void Equals_MetricName_WhenDifferentGeneration_ReturnsFalse()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            MetricName other = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen2);

            bool result = sut.Equals(other);

            Assert.False(result);
            Assert.NotEqual(sut.Generation, ((GcMetricName)other).Generation);
        }

        [Fact]
        public void Equals_MetricName_WhenDifferentConcreteType_ReturnsFalse()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            MetricName other = new NBench.Metrics.Counters.CounterMetricName("myCounter");

            bool result = sut.Equals(other);

            Assert.False(result);
            Assert.NotNull(sut.ToString());
        }

        // ScenarioId: SCN-27a50e24
        [Fact]
        public void ToHumanFriendlyString_HappyPath()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);

            string result = sut.ToHumanFriendlyString();

            Assert.NotNull(result);
            Assert.Equal(sut.ToString(), result);
        }

        [Fact]
        public void ToHumanFriendlyString_ContainsExpectedValues()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen2);

            string result = sut.ToHumanFriendlyString();

            Assert.Contains("TotalCollections", result);
            Assert.Contains("Gen2", result);
        }

        // ScenarioId: SCN-65346edc
        [Fact]
        public void Equals_HappyPath()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            var other = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);

            // Test via == operator
            bool result = (sut == other);

            Assert.True(result);
            Assert.Equal(sut.Generation, other.Generation);
        }

        [Fact]
        public void OperatorNotEquals_ReturnsTrue_WhenDifferent()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            var other = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen1);

            bool result = (sut != other);

            Assert.True(result);
            Assert.NotEqual(sut.Generation, other.Generation);
        }

        [Fact]
        public void Constructor_SetsPropertiesCorrectly()
        {
            var sut = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen2);

            Assert.Equal(GcMetric.TotalCollections, sut.Metric);
            Assert.Equal(GcGeneration.Gen2, sut.Generation);
            Assert.Equal("TotalCollections [Gen2]", sut.ToString());
        }
    }
}
