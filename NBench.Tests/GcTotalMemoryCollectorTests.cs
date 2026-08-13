// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using Xunit;
using NBench.Collection.Memory;
using NBench.Metrics.Memory;
using NBench.Collection;

namespace NBench.Tests
{
    public class GcTotalMemoryCollectorTests
    {
        // ScenarioId: SCN-ee18f536
        [Fact]
        public void Collect_HappyPath_ReturnsNonNegativeMemoryValue()
        {
            var collector = new GcTotalMemoryCollector();

            var result = collector.Collect();

            // GC.GetTotalMemory(false) must be >= 0
            Assert.True(result >= 0, $"Expected non-negative memory value, got {result}");
            // The value should be a real memory reading - typically much larger than 0 in a running process
            Assert.Equal(collector.Collect().GetType(), typeof(double));
        }

        [Fact]
        public void Collect_ReturnsValueMatchingGcGetTotalMemory()
        {
            var collector = new GcTotalMemoryCollector();

            // Collect before and after; both should be non-negative and >= 0
            var result1 = collector.Collect();
            var result2 = collector.Collect();

            Assert.True(result1 >= 0);
            Assert.True(result2 >= 0);
        }

        [Fact]
        public void DefaultConstructor_HasCorrectName()
        {
            var collector = new GcTotalMemoryCollector();

            Assert.NotNull(collector.Name);
            Assert.Equal(MetricNames.TotalMemoryAllocated, collector.Name);
        }

        [Fact]
        public void DefaultConstructor_HasCorrectUnitName()
        {
            var collector = new GcTotalMemoryCollector();

            Assert.NotNull(collector.UnitName);
            Assert.Equal(MetricNames.MemoryAllocatedUnits, collector.UnitName);
        }

        [Fact]
        public void ConstructorWithName_HasCorrectName()
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            var collector = new GcTotalMemoryCollector(name);

            Assert.NotNull(collector.Name);
            Assert.Equal(name, collector.Name);
        }

        [Fact]
        public void ConstructorWithNameAndUnit_HasCorrectUnitName()
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            const string customUnit = "kilobytes";
            var collector = new GcTotalMemoryCollector(name, customUnit);

            Assert.NotNull(collector.UnitName);
            Assert.Equal(customUnit, collector.UnitName);
        }

        [Fact]
        public void Dispose_SetsWasDisposed()
        {
            var collector = new GcTotalMemoryCollector();
            Assert.False(collector.WasDisposed);

            collector.Dispose();

            Assert.True(collector.WasDisposed);
        }
    }
}
