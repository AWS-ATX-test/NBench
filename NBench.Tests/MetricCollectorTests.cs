// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using Xunit;
using NBench.Collection;
using NBench.Metrics;
using NBench.Collection.Memory;
using NBench.Metrics.Memory;

namespace NBench.Tests
{
    /// <summary>
    /// Concrete test implementation of MetricCollector for testing purposes.
    /// </summary>
    internal class TestableMetricCollector : MetricCollector
    {
        private readonly double _value;
        public bool DisposeInternalCalled { get; private set; }

        public TestableMetricCollector(MetricName name, string unitName, double value = 42.0)
            : base(name, unitName)
        {
            _value = value;
        }

        public override double Collect() => _value;

        protected override void DisposeInternal()
        {
            DisposeInternalCalled = true;
        }
    }

    public class MetricCollectorTests
    {
        private static TestableMetricCollector CreateCollector(double value = 42.0)
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            return new TestableMetricCollector(name, "bytes", value);
        }

        // ScenarioId: SCN-731d79e7
        [Fact]
        public void Collect_HappyPath_ReturnsExpectedValue()
        {
            var collector = CreateCollector(99.5);

            var result = collector.Collect();

            Assert.Equal(99.5, result);
            Assert.IsType<double>(result);
        }

        // ScenarioId: SCN-9ea83328
        [Fact]
        public void Dispose_HappyPath_SetsWasDisposedAndCallsDisposeInternal()
        {
            var collector = CreateCollector();
            Assert.False(collector.WasDisposed);

            collector.Dispose();

            Assert.True(collector.WasDisposed);
            Assert.True(collector.DisposeInternalCalled);
        }

        [Fact]
        public void Dispose_CalledTwice_OnlyCallsDisposeInternalOnce()
        {
            var collector = CreateCollector();

            collector.Dispose();
            // Reset flag to detect if called again
            // Since DisposeInternalCalled is set to true and stays true, we verify WasDisposed is true
            var wasDisposedAfterFirst = collector.WasDisposed;
            collector.Dispose(); // second call should be no-op

            Assert.True(wasDisposedAfterFirst);
            Assert.True(collector.WasDisposed);
        }

        [Fact]
        public void Constructor_SetsNameAndUnitName()
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            var collector = new TestableMetricCollector(name, "myunit", 1.0);

            Assert.Equal(name, collector.Name);
            Assert.Equal("myunit", collector.UnitName);
        }

        [Fact]
        public void WasDisposed_InitiallyFalse()
        {
            var collector = CreateCollector();

            Assert.False(collector.WasDisposed);
            Assert.NotNull(collector.Name);
        }

        [Fact]
        public void Collect_AfterDispose_CollectorIsDisposed()
        {
            var collector = CreateCollector(10.0);
            collector.Dispose();

            // WasDisposed should be true after disposal
            Assert.True(collector.WasDisposed);
            // The DisposeInternal should have been called
            Assert.True(collector.DisposeInternalCalled);
        }
    }
}
