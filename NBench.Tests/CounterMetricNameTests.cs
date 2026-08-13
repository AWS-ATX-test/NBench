// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using NBench.Metrics;
using NBench.Metrics.Counters;
using Xunit;

namespace NBench.Tests
{
    public class CounterMetricNameTests
    {
        // ScenarioId: SCN-2bc0df05
        [Fact]
        public void Equals_Object_HappyPath()
        {
            var sut = new CounterMetricName("myCounter");
            object other = new CounterMetricName("myCounter");

            bool result = sut.Equals(other);

            Assert.True(result);
            Assert.Equal("myCounter", sut.CounterName);
        }

        [Fact]
        public void Equals_Object_WhenNull_ReturnsFalse()
        {
            var sut = new CounterMetricName("myCounter");

            bool result = sut.Equals((object)null);

            Assert.False(result);
            Assert.Equal("myCounter", sut.CounterName);
        }

        [Fact]
        public void Equals_Object_WhenSelf_ReturnsTrue()
        {
            var sut = new CounterMetricName("myCounter");

            bool result = sut.Equals((object)sut);

            Assert.True(result);
            Assert.Equal("myCounter", sut.CounterName);
        }

        [Fact]
        public void Equals_Object_WhenDifferentName_ReturnsFalse()
        {
            var sut = new CounterMetricName("counter1");
            object other = new CounterMetricName("counter2");

            bool result = sut.Equals(other);

            Assert.False(result);
            Assert.NotEqual(sut.CounterName, ((CounterMetricName)other).CounterName);
        }

        [Fact]
        public void Equals_Object_WhenDifferentType_ReturnsFalse()
        {
            var sut = new CounterMetricName("myCounter");

            bool result = sut.Equals("a string");

            Assert.False(result);
            Assert.NotNull(sut.CounterName);
        }

        // ScenarioId: SCN-f1399613
        [Fact]
        public void GetHashCode_HappyPath()
        {
            var sut = new CounterMetricName("myCounter");
            var other = new CounterMetricName("myCounter");

            int hash1 = sut.GetHashCode();
            int hash2 = other.GetHashCode();

            Assert.Equal(hash1, hash2);
            Assert.Equal("myCounter".GetHashCode(), hash1);
        }

        [Fact]
        public void GetHashCode_DifferentNames_ReturnsDifferentHash()
        {
            var sut1 = new CounterMetricName("counter1");
            var sut2 = new CounterMetricName("counter2");

            int hash1 = sut1.GetHashCode();
            int hash2 = sut2.GetHashCode();

            Assert.NotEqual(hash1, hash2);
            Assert.NotEqual(0, hash1);
        }

        // ScenarioId: SCN-19ece2cc
        [Fact]
        public void Equals_MetricName_HappyPath()
        {
            var sut = new CounterMetricName("myCounter");
            MetricName other = new CounterMetricName("myCounter");

            bool result = sut.Equals(other);

            Assert.True(result);
            Assert.Equal("myCounter", sut.CounterName);
        }

        [Fact]
        public void Equals_MetricName_WhenDifferentName_ReturnsFalse()
        {
            var sut = new CounterMetricName("counter1");
            MetricName other = new CounterMetricName("counter2");

            bool result = sut.Equals(other);

            Assert.False(result);
            Assert.NotEqual(sut.CounterName, ((CounterMetricName)other).CounterName);
        }

        [Fact]
        public void Equals_MetricName_WhenDifferentType_ReturnsFalse()
        {
            var sut = new CounterMetricName("myCounter");
            // Use a GcMetricName which is a different MetricName subtype
            MetricName other = new NBench.Metrics.GarbageCollection.GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);

            bool result = sut.Equals(other);

            Assert.False(result);
            Assert.NotNull(sut.CounterName);
        }

        // ScenarioId: SCN-242f64de
        [Fact]
        public void ToHumanFriendlyString_HappyPath()
        {
            var sut = new CounterMetricName("myCounter");

            string result = sut.ToHumanFriendlyString();

            Assert.Equal("[Counter] myCounter", result);
            Assert.Equal(sut.ToString(), result);
        }

        // ScenarioId: SCN-ff71e8cf
        [Fact]
        public void ToString_HappyPath()
        {
            var sut = new CounterMetricName("myCounter");

            string result = sut.ToString();

            Assert.Equal("[Counter] myCounter", result);
            Assert.NotNull(result);
        }

        [Fact]
        public void ToString_ContainsCounterName()
        {
            var sut = new CounterMetricName("specialName");

            string result = sut.ToString();

            Assert.Contains("specialName", result);
            Assert.Contains("[Counter]", result);
        }

        // ScenarioId: SCN-af53eab4
        [Fact]
        public void Equals_HappyPath()
        {
            var sut = new CounterMetricName("myCounter");
            var other = new CounterMetricName("myCounter");

            // Test via == operator which uses static Equals
            bool result = (sut == other);

            Assert.True(result);
            Assert.Equal(sut.CounterName, other.CounterName);
        }

        [Fact]
        public void OperatorNotEquals_ReturnsTrue_WhenDifferent()
        {
            var sut = new CounterMetricName("counter1");
            var other = new CounterMetricName("counter2");

            bool result = (sut != other);

            Assert.True(result);
            Assert.NotEqual(sut.CounterName, other.CounterName);
        }

        [Fact]
        public void Constructor_SetsCounterName()
        {
            var sut = new CounterMetricName("testCounter");

            Assert.Equal("testCounter", sut.CounterName);
            Assert.Equal("[Counter] testCounter", sut.ToString());
        }
    }
}
