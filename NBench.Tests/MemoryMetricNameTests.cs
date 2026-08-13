// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using NBench.Metrics;
using NBench.Metrics.Memory;
using Xunit;

namespace NBench.Tests
{
    public class MemoryMetricNameTests
    {
        // ScenarioId: SCN-a5bbc036
        [Fact]
        public void equals_object_happy_path()
        {
            var name1 = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            var name2 = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);

            bool result = name1.Equals((object)name2);

            Assert.True(result);
            Assert.Equal(name1.Metric, name2.Metric);
        }

        // ScenarioId: SCN-9f367462
        [Fact]
        public void gethashcode_happy_path()
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);

            int hash = name.GetHashCode();
            int expectedHash = (int)MemoryMetric.TotalBytesAllocated;

            Assert.Equal(expectedHash, hash);
            Assert.Equal((int)MemoryMetric.TotalBytesAllocated, hash);
        }

        // ScenarioId: SCN-2c4b2625
        [Fact]
        public void equals_metricname_happy_path()
        {
            var name1 = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            var name2 = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);

            bool result = name1.Equals((MetricName)name2);

            Assert.True(result);
            Assert.Equal(name1.GetHashCode(), name2.GetHashCode());
        }

        // ScenarioId: SCN-4bf77517
        [Fact]
        public void tohumanfriendlystring_happy_path()
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);

            string result = name.ToHumanFriendlyString();

            Assert.NotNull(result);
            Assert.Equal(MemoryMetric.TotalBytesAllocated.ToString(), result);
        }

        // ScenarioId: SCN-3449b444
        [Fact]
        public void tostring_happy_path()
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);

            string result = name.ToString();

            Assert.NotNull(result);
            Assert.Equal("TotalBytesAllocated", result);
        }

        // ScenarioId: SCN-e81e95d0
        [Fact]
        public void equals_happy_path()
        {
            var name1 = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            var name2 = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);

            bool result = name1.Equals(name2);

            Assert.True(result);
            Assert.Equal(name1.GetHashCode(), name2.GetHashCode());
        }

        [Fact]
        public void Equals_Object_Null_ReturnsFalse()
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);

            bool result = name.Equals((object)null);

            Assert.False(result);
            Assert.NotNull(name);
        }

        [Fact]
        public void Equals_SameReference_ReturnsTrue()
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);

            bool result = name.Equals((object)name);

            Assert.True(result);
            Assert.Equal(MemoryMetric.TotalBytesAllocated, name.Metric);
        }

        [Fact]
        public void Equals_DifferentType_ReturnsFalse()
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            var other = "not a metric name";

            bool result = name.Equals((object)other);

            Assert.False(result);
            Assert.NotNull(name);
        }

        [Fact]
        public void Equals_MetricName_NonMemoryMetricName_ReturnsFalse()
        {
            var memName = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            // Use a different MetricName subtype via TimingMetricName
            var timingName = new NBench.Metrics.Timing.TimingMetricName();

            bool result = memName.Equals((MetricName)timingName);

            Assert.False(result);
            Assert.NotEqual(memName.GetHashCode(), timingName.GetHashCode());
        }

        [Fact]
        public void OperatorEquals_SameValues_ReturnsTrue()
        {
            var name1 = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            var name2 = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);

            bool result = name1 == name2;

            Assert.True(result);
            Assert.False(name1 != name2);
        }

        [Fact]
        public void ToHumanFriendlyString_EqualsToString()
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);

            string humanFriendly = name.ToHumanFriendlyString();
            string toString = name.ToString();

            Assert.Equal(humanFriendly, toString);
            Assert.NotEmpty(humanFriendly);
        }
    }
}
