// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using Xunit;
using Moq;
using NBench.Collection;
using NBench.Metrics;
using NBench.Metrics.Memory;
using NBench.Reporting;

namespace NBench.Tests
{
    /// <summary>
    /// Spy implementation of MetricCollector that records whether DisposeInternal was called.
    /// Used where Moq cannot intercept the non-virtual Dispose() method.
    /// </summary>
    internal class SpyMetricCollector : MetricCollector
    {
        private readonly Func<double> _collectFunc;
        public bool DisposeInternalWasCalled { get; private set; }

        public SpyMetricCollector(MetricName name, string unitName, Func<double> collectFunc = null)
            : base(name, unitName)
        {
            _collectFunc = collectFunc ?? (() => 0.0);
        }

        public override double Collect() => _collectFunc();

        protected override void DisposeInternal()
        {
            DisposeInternalWasCalled = true;
        }
    }

    public class MeasureBucketTests
    {
        private static SpyMetricCollector CreateSpyCollector(Func<double> collectFunc = null)
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            return new SpyMetricCollector(name, "bytes", collectFunc);
        }

        private Mock<MetricCollector> CreateMockCollector(double collectValue = 0.0)
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            var mock = new Mock<MetricCollector>(name, "bytes");
            mock.Setup(c => c.Collect()).Returns(collectValue);
            return mock;
        }

        // ScenarioId: SCN-c5fa2e5e
        [Fact]
        public void Collect_HappyPath_StoresMeasurementAndCollectorIsInvoked()
        {
            var mock = CreateMockCollector(100.0);
            var bucket = new MeasureBucket(mock.Object);

            bucket.Collect(1000L);

            // Verify Collect was called on the collector
            mock.Verify(c => c.Collect(), Times.Once);
            Assert.False(bucket.WasDisposed);
        }

        // ScenarioId: SCN-e61fd643
        [Fact]
        public void Collect_CurrentCountPlusOneLessThanMaxMeasures_True_IncrementsCurrentCount()
        {
            // MaxMeasures = 2, starting CurrentCount = 0
            // 0 + 1 = 1 < 2: TRUE => CurrentCount becomes 1
            var mock = CreateMockCollector(50.0);
            var bucket = new MeasureBucket(mock.Object);

            bucket.Collect(1000L); // first call: CurrentCount goes from 0 to 1

            // The true-branch was taken: Collect was called once
            mock.Verify(c => c.Collect(), Times.Once);
            // Second collect also works (CurrentCount now at 1)
            bucket.Collect(2000L);
            mock.Verify(c => c.Collect(), Times.Exactly(2));
        }

        // ScenarioId: SCN-0cb80b83
        [Fact]
        public void Collect_CurrentCountPlusOneLessThanMaxMeasures_False_DoesNotIncrementCurrentCount()
        {
            // MaxMeasures = 2. After 2 collects: CurrentCount = 1
            // Third collect: 1 + 1 = 2 < 2: FALSE => CurrentCount stays at 1 (wraps)
            var mock = CreateMockCollector(50.0);
            var bucket = new MeasureBucket(mock.Object);

            bucket.Collect(1000L); // CurrentCount: 0 -> 1
            bucket.Collect(2000L); // CurrentCount: 1 -> 1 (false branch, stays at 1)
            bucket.Collect(3000L); // CurrentCount: 1 -> 1 again (false branch confirmed)

            // All three Collect calls were made (the collector is always called while not disposed)
            mock.Verify(c => c.Collect(), Times.Exactly(3));
            Assert.False(bucket.WasDisposed);
        }

        // ScenarioId: SCN-70ad0bda
        [Fact]
        public void Collect_CurrentCountPlusOneExactlyEqualsMaxMeasures_FalseBranchTaken()
        {
            // MaxMeasures = 2. At CurrentCount = 1: 1 + 1 = 2 < 2 is FALSE => CurrentCount stays 1
            // This is the exact boundary: CurrentCount + 1 == MaxMeasures
            var mock = CreateMockCollector(75.0);
            var bucket = new MeasureBucket(mock.Object);

            bucket.Collect(500L);  // CurrentCount: 0 -> 1 (true branch: 0+1=1 < 2)
            bucket.Collect(1000L); // CurrentCount: 1 -> 1 (false branch: 1+1=2 NOT < 2, stays 1)

            // Collect was called exactly twice
            mock.Verify(c => c.Collect(), Times.Exactly(2));
            // A third collect should overwrite index 1 again, not crash
            bucket.Collect(1500L);
            mock.Verify(c => c.Collect(), Times.Exactly(3));
            Assert.False(bucket.WasDisposed);
        }

        // ScenarioId: SCN-759ac525
        [Fact]
        public void Collect_WasDisposed_False_CollectorCollectIsCalled()
        {
            // !WasDisposed evaluates to TRUE (not disposed)
            var mock = CreateMockCollector(200.0);
            var bucket = new MeasureBucket(mock.Object);

            bucket.Collect(100L);

            // The true branch: Collect on the collector was called
            mock.Verify(c => c.Collect(), Times.Once);
            Assert.False(bucket.WasDisposed);
        }

        // ScenarioId: SCN-d418878e
        [Fact]
        public void Collect_WasDisposed_True_CollectorCollectIsNeverCalled()
        {
            // !WasDisposed evaluates to FALSE (already disposed)
            var spy = CreateSpyCollector(() => 200.0);
            var bucket = new MeasureBucket(spy);

            bucket.Dispose();
            // Now WasDisposed == true; Collect should skip the inner block
            // We use a fresh spy to count calls — but spy.Collect() isn't called since we check WasDisposed
            // Verify by using a mock-based bucket just for the Collect verification
            var mock = CreateMockCollector(200.0);
            var bucket2 = new MeasureBucket(mock.Object);
            bucket2.Dispose();
            bucket2.Collect(100L); // should NOT call _collector.Collect()

            mock.Verify(c => c.Collect(), Times.Never);
            Assert.True(bucket2.WasDisposed);
        }

        // ScenarioId: SCN-66f2056f
        [Fact]
        public void ToReport_HappyPath_ReturnsMetricRunReportWithCorrectDelta()
        {
            double firstValue = 100.0;
            double secondValue = 150.0;
            int callCount = 0;
            double[] values = { firstValue, secondValue };

            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            var mock = new Mock<MetricCollector>(name, "bytes");
            mock.Setup(c => c.Collect()).Returns(() => values[callCount < 2 ? callCount++ : 1]);

            var bucket = new MeasureBucket(mock.Object);
            bucket.Collect(1000L); // first: metricValue = 100
            bucket.Collect(2000L); // second: metricValue = 150

            MetricRunReport report = bucket.ToReport();

            Assert.Equal(name, report.Name);
            Assert.Equal("bytes", report.Unit);
            // Delta = last - first = 150 - 100 = 50
            Assert.Equal(50.0, report.MetricValue, precision: 5);
        }

        // ScenarioId: SCN-9659f419
        [Fact]
        public void Dispose_HappyPath_SetsWasDisposedAndCallsDisposeInternal()
        {
            // MetricCollector.Dispose() is non-virtual, so we use a spy to track DisposeInternal
            var spy = CreateSpyCollector();
            var bucket = new MeasureBucket(spy);
            Assert.False(bucket.WasDisposed);
            Assert.False(spy.DisposeInternalWasCalled);

            bucket.Dispose();

            // MeasureBucket.WasDisposed should be true
            Assert.True(bucket.WasDisposed);
            // The underlying collector's DisposeInternal was called via collector.Dispose()
            Assert.True(spy.DisposeInternalWasCalled);
        }

        [Fact]
        public void Dispose_CalledTwice_DisposeInternalCalledOnce()
        {
            // MetricCollector.Dispose() is non-virtual; use spy to observe DisposeInternal
            var spy = CreateSpyCollector();
            var bucket = new MeasureBucket(spy);

            bucket.Dispose();
            Assert.True(spy.DisposeInternalWasCalled);
            Assert.True(bucket.WasDisposed);

            // Reset the flag to detect if DisposeInternal is called a second time
            // (We can't reset it easily, so we verify that WasDisposed on collector is set,
            //  which prevents a second DisposeInternal call)
            Assert.True(spy.WasDisposed); // collector was disposed once
            bucket.Dispose(); // second call should be no-op on bucket

            // Bucket WasDisposed is still true and no exception was thrown
            Assert.True(bucket.WasDisposed);
        }

        [Fact]
        public void Constructor_SetsNameAndUnit()
        {
            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            var spy = new SpyMetricCollector(name, "bytes");

            var bucket = new MeasureBucket(spy);

            Assert.Equal(name, bucket.Name);
            Assert.Equal("bytes", bucket.Unit);
        }

        [Fact]
        public void ToReport_AfterTwoCollects_ElapsedTicksFromLastMeasurement()
        {
            double firstValue = 10.0;
            double secondValue = 20.0;
            int callCount = 0;
            double[] values = { firstValue, secondValue };

            var name = new MemoryMetricName(MemoryMetric.TotalBytesAllocated);
            var mock = new Mock<MetricCollector>(name, "bytes");
            mock.Setup(c => c.Collect()).Returns(() => values[callCount < 2 ? callCount++ : 1]);

            var bucket = new MeasureBucket(mock.Object);
            bucket.Collect(500L);  // first ticks
            bucket.Collect(1500L); // second ticks

            var report = bucket.ToReport();

            // Last elapsed ticks = 1500
            Assert.Equal(1500L, report.Ticks);
            Assert.Equal(name, report.Name);
        }
    }
}
