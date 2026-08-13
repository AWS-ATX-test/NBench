// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using Xunit;
using NBench.Metrics;

namespace NBench.Tests
{
    public class MetricMeasurementTests
    {
        // ScenarioId: SCN-a82de145
        [Fact]
        public void Equals_HappyPath_SameValues_ReturnsTrue()
        {
            var m1 = new MetricMeasurement(1000L, 42.0);
            var m2 = new MetricMeasurement(1000L, 42.0);

            var result = m1.Equals(m2);

            Assert.True(result);
            Assert.Equal(m1.ElapsedTicks, m2.ElapsedTicks);
        }

        [Fact]
        public void Equals_DifferentTicks_ReturnsFalse()
        {
            var m1 = new MetricMeasurement(1000L, 42.0);
            var m2 = new MetricMeasurement(2000L, 42.0);

            var result = m1.Equals(m2);

            Assert.False(result);
            Assert.NotEqual(m1.ElapsedTicks, m2.ElapsedTicks);
        }

        [Fact]
        public void Equals_DifferentMetricValues_ReturnsFalse()
        {
            var m1 = new MetricMeasurement(1000L, 10.0);
            var m2 = new MetricMeasurement(1000L, 99.0);

            var result = m1.Equals(m2);

            Assert.False(result);
            Assert.NotEqual(m1.MetricValue, m2.MetricValue);
        }

        // ScenarioId: SCN-86aab51a
        [Fact]
        public void Equals_Object_NullObj_ReturnsFalse()
        {
            // ReferenceEquals(null, obj) == TRUE => return false
            var m = new MetricMeasurement(100L, 5.0);

            var result = m.Equals((object)null);

            Assert.False(result);
            // Verify false-branch did not execute by checking properties remain untouched
            Assert.Equal(100L, m.ElapsedTicks);
        }

        // ScenarioId: SCN-fc27bb13
        [Fact]
        public void Equals_Object_NonNullSameValue_ReturnsTrue()
        {
            // ReferenceEquals(null, obj) == FALSE => proceeds to type check
            var m1 = new MetricMeasurement(500L, 3.14);
            object m2 = new MetricMeasurement(500L, 3.14);

            var result = m1.Equals(m2);

            Assert.True(result);
            Assert.Equal(m1.ElapsedTicks, ((MetricMeasurement)m2).ElapsedTicks);
        }

        [Fact]
        public void Equals_Object_DifferentType_ReturnsFalse()
        {
            var m = new MetricMeasurement(100L, 5.0);
            object other = "not a MetricMeasurement";

            var result = m.Equals(other);

            Assert.False(result);
            Assert.Equal(100L, m.ElapsedTicks);
        }

        // ScenarioId: SCN-f35fd387
        [Fact]
        public void GetHashCode_HappyPath_SameValuesSameHashCode()
        {
            var m1 = new MetricMeasurement(1234L, 56.78);
            var m2 = new MetricMeasurement(1234L, 56.78);

            var hash1 = m1.GetHashCode();
            var hash2 = m2.GetHashCode();

            Assert.Equal(hash1, hash2);
            Assert.IsType<int>(hash1);
        }

        [Fact]
        public void GetHashCode_DifferentValues_DifferentHashCodes()
        {
            var m1 = new MetricMeasurement(1234L, 56.78);
            var m2 = new MetricMeasurement(9999L, 0.0);

            var hash1 = m1.GetHashCode();
            var hash2 = m2.GetHashCode();

            // In general different values should have different hashes (not guaranteed, but for well-chosen values)
            Assert.NotEqual(hash1, hash2);
        }

        [Fact]
        public void Constructor_SetsPropertiesCorrectly()
        {
            var m = new MetricMeasurement(999L, 1.5);

            Assert.Equal(999L, m.ElapsedTicks);
            Assert.Equal(1.5, m.MetricValue, precision: 6);
        }

        [Fact]
        public void EqualityOperator_SameValues_ReturnsTrue()
        {
            var m1 = new MetricMeasurement(100L, 1.0);
            var m2 = new MetricMeasurement(100L, 1.0);

            Assert.True(m1 == m2);
            Assert.False(m1 != m2);
        }

        [Fact]
        public void InequalityOperator_DifferentValues_ReturnsTrue()
        {
            var m1 = new MetricMeasurement(100L, 1.0);
            var m2 = new MetricMeasurement(200L, 2.0);

            Assert.True(m1 != m2);
            Assert.False(m1 == m2);
        }

        [Fact]
        public void Equals_MetricValuesWithinPrecisionTolerance_ReturnsTrue()
        {
            // Values differ by less than PrecisionTolerance (0.000001)
            var m1 = new MetricMeasurement(1000L, 10.0);
            var m2 = new MetricMeasurement(1000L, 10.0 + MetricMeasurement.PrecisionTolerance / 2);

            var result = m1.Equals(m2);

            Assert.True(result);
            Assert.Equal(m1.ElapsedTicks, m2.ElapsedTicks);
        }

        [Fact]
        public void Equals_MetricValuesExceedingPrecisionTolerance_ReturnsFalse()
        {
            // Values differ by more than PrecisionTolerance (0.000001)
            var m1 = new MetricMeasurement(1000L, 10.0);
            var m2 = new MetricMeasurement(1000L, 10.0 + MetricMeasurement.PrecisionTolerance * 2);

            var result = m1.Equals(m2);

            Assert.False(result);
        }
    }
}
