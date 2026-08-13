// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Threading;
using Xunit;
using NBench.Collection.Timing;
using NBench.Metrics.Timing;
using NBench.Collection;

namespace NBench.Tests
{
    public class TimingCollectorTests
    {
        // ScenarioId: SCN-56ef868a
        [Fact]
        public void Collect_HappyPath_ReturnsNonNegativeElapsedMilliseconds()
        {
            var collector = new TimingCollector();

            var result = collector.Collect();

            // ElapsedMilliseconds must be >= 0
            Assert.True(result >= 0, $"Expected non-negative elapsed ms, got {result}");
            Assert.IsType<double>(result);
        }

        [Fact]
        public void Collect_CalledTwice_SecondCallIsGreaterOrEqualToFirst()
        {
            var collector = new TimingCollector();

            var first = collector.Collect();
            Thread.Sleep(1); // ensure some time passes
            var second = collector.Collect();

            Assert.True(second >= first, $"Expected second >= first, got {first} and {second}");
            Assert.True(first >= 0);
        }

        [Fact]
        public void DefaultConstructor_UsesDefaultTimingMetricName()
        {
            var collector = new TimingCollector();

            Assert.NotNull(collector.Name);
            Assert.Equal(TimingMetricName.Default, collector.Name);
        }

        [Fact]
        public void ConstructorWithName_UsesProvidedName()
        {
            var name = new TimingMetricName("CustomTimer");
            var collector = new TimingCollector(name);

            Assert.NotNull(collector.Name);
            Assert.Equal(name, collector.Name);
        }

        [Fact]
        public void ConstructorWithNameAndUnit_HasCorrectUnitName()
        {
            var name = new TimingMetricName("MyTimer");
            var collector = new TimingCollector(name, "ms");

            Assert.Equal("ms", collector.UnitName);
            Assert.Equal(name, collector.Name);
        }

        [Fact]
        public void Dispose_SetsWasDisposed()
        {
            var collector = new TimingCollector();
            Assert.False(collector.WasDisposed);

            collector.Dispose();

            Assert.True(collector.WasDisposed);
        }
    }
}
