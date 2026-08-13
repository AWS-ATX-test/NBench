// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using NBench.Metrics;
using NBench.Metrics.Timing;
using Xunit;

namespace NBench.Tests
{
    public class TimingMetricNameTests
    {
        // ScenarioId: SCN-c0c6af45
        [Fact]
        public void equals_object_happy_path()
        {
            var name1 = new TimingMetricName();
            var name2 = new TimingMetricName();

            bool result = name1.Equals((object)name2);

            Assert.True(result);
            Assert.Equal(name1.ToString(), name2.ToString());
        }

        // ScenarioId: SCN-1646a23d
        [Fact]
        public void gethashcode_happy_path()
        {
            var name = new TimingMetricName("Elapsed Time");

            int hash = name.GetHashCode();
            int expectedHash = "Elapsed Time".GetHashCode();

            Assert.Equal(expectedHash, hash);
            Assert.Equal(hash, name.GetHashCode());
        }

        // ScenarioId: SCN-311597c9
        [Fact]
        public void equals_metricname_happy_path()
        {
            var name1 = new TimingMetricName();
            var name2 = new TimingMetricName();

            bool result = name1.Equals((MetricName)name2);

            Assert.True(result);
            Assert.Equal(name1.GetHashCode(), name2.GetHashCode());
        }

        // ScenarioId: SCN-b734b9a5
        [Fact]
        public void tohumanfriendlystring_happy_path()
        {
            var name = new TimingMetricName("TestTimer");

            string result = name.ToHumanFriendlyString();

            Assert.NotNull(result);
            Assert.Equal("TestTimer", result);
        }

        // ScenarioId: SCN-11604b32
        [Fact]
        public void tostring_happy_path()
        {
            var name = new TimingMetricName();

            string result = name.ToString();

            Assert.NotNull(result);
            Assert.Equal(TimingMetricName.DefaultName, result);
        }

        // ScenarioId: SCN-c6e6503f
        [Fact]
        public void equals_happy_path()
        {
            var name1 = new TimingMetricName("SomeTimer");
            var name2 = new TimingMetricName("SomeTimer");

            bool result = name1.Equals(name2);

            Assert.True(result);
            Assert.Equal(name1.GetHashCode(), name2.GetHashCode());
        }

        [Fact]
        public void Equals_Object_Null_ReturnsFalse()
        {
            var name = new TimingMetricName();

            bool result = name.Equals((object)null);

            Assert.False(result);
            Assert.NotNull(name);
        }

        [Fact]
        public void Equals_Object_SameReference_ReturnsTrue()
        {
            var name = new TimingMetricName();

            bool result = name.Equals((object)name);

            Assert.True(result);
            Assert.Equal(TimingMetricName.DefaultName, name.ToString());
        }

        [Fact]
        public void Equals_DifferentNames_ReturnsFalse()
        {
            var name1 = new TimingMetricName("Timer1");
            var name2 = new TimingMetricName("Timer2");

            bool result = name1.Equals((object)name2);

            Assert.False(result);
            Assert.NotEqual(name1.GetHashCode(), name2.GetHashCode());
        }

        [Fact]
        public void Equals_MetricName_NonTimingType_ReturnsFalse()
        {
            var timingName = new TimingMetricName();
            var memName = new NBench.Metrics.Memory.MemoryMetricName(MemoryMetric.TotalBytesAllocated);

            bool result = timingName.Equals((MetricName)memName);

            Assert.False(result);
            Assert.NotEqual(timingName.GetHashCode(), memName.GetHashCode());
        }

        [Fact]
        public void DefaultName_IsElapsedTime()
        {
            Assert.Equal("Elapsed Time", TimingMetricName.DefaultName);
            Assert.Equal(TimingMetricName.DefaultName, TimingMetricName.Default.ToString());
        }

        [Fact]
        public void OperatorEquals_SameValues_ReturnsTrue()
        {
            var name1 = new TimingMetricName("Test");
            var name2 = new TimingMetricName("Test");

            bool result = name1 == name2;

            Assert.True(result);
            Assert.False(name1 != name2);
        }

        [Fact]
        public void ToHumanFriendlyString_EqualsToString()
        {
            var name = new TimingMetricName("SomeMetric");

            string humanFriendly = name.ToHumanFriendlyString();
            string toString = name.ToString();

            Assert.Equal(humanFriendly, toString);
            Assert.Equal("SomeMetric", humanFriendly);
        }
    }
}
