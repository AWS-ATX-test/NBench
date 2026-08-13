// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Linq;
using Moq;
using NBench.Collection.Counters;
using NBench.Metrics;
using NBench.Metrics.Counters;
using NBench.Reporting;
using NBench.Util;
using Xunit;

namespace NBench.Tests
{
    public class BenchmarkRunTests
    {
        private static MeasureBucket CreateMeasureBucket(string counterName = "testCounter")
        {
            var metricName = new CounterMetricName(counterName);
            var atomicCounter = new AtomicCounter(0);
            var collector = new CounterMetricCollector(metricName, "ops", atomicCounter);
            return new MeasureBucket(collector);
        }

        private static BenchmarkRun CreateBenchmarkRun(int measureCount = 1)
        {
            var measures = Enumerable.Range(0, measureCount)
                .Select(i => CreateMeasureBucket($"counter{i}"))
                .ToList();
            var trace = new Mock<IBenchmarkTrace>().Object;
            return new BenchmarkRun(measures, new List<Counter>(), trace);
        }

        // ScenarioId: SCN-60b34771
        [Fact]
        public void Sample_HappyPath()
        {
            var measure = CreateMeasureBucket("testCounter");
            var trace = new Mock<IBenchmarkTrace>().Object;
            var sut = new BenchmarkRun(new List<MeasureBucket> { measure }, new List<Counter>(), trace);

            // Sample should not throw and collects data
            sut.Sample(100L);

            Assert.Equal(1, sut.MeasureCount);
            Assert.False(sut.WasDisposed);
        }

        [Fact]
        public void Sample_WithMultipleMeasures_CollectsAllMeasures()
        {
            var m1 = CreateMeasureBucket("c1");
            var m2 = CreateMeasureBucket("c2");
            var trace = new Mock<IBenchmarkTrace>().Object;
            var sut = new BenchmarkRun(new List<MeasureBucket> { m1, m2 }, new List<Counter>(), trace);

            sut.Sample(200L);

            Assert.Equal(2, sut.MeasureCount);
            Assert.False(sut.WasDisposed);
        }

        // ScenarioId: SCN-6c47597d
        [Fact]
        public void Sample_ForLoopZeroIterations_WhenMeasureCountIsZero()
        {
            // MeasureCount = measures.Count; if 0, loop body never runs
            var trace = new Mock<IBenchmarkTrace>().Object;
            var sut = new BenchmarkRun(new List<MeasureBucket>(), new List<Counter>(), trace);

            // Should not throw, loop simply does nothing
            sut.Sample(100L);

            Assert.Equal(0, sut.MeasureCount);
            Assert.Empty(sut.Measures);
        }

        // ScenarioId: SCN-cb2b38d2
        [Fact]
        public void Dispose_HappyPath()
        {
            var measure = CreateMeasureBucket("testCounter");
            var trace = new Mock<IBenchmarkTrace>().Object;
            var sut = new BenchmarkRun(new List<MeasureBucket> { measure }, new List<Counter>(), trace);

            sut.Dispose();

            Assert.True(sut.WasDisposed);
            Assert.True(measure.WasDisposed);
        }

        [Fact]
        public void Dispose_CalledTwice_DoesNotThrow()
        {
            var sut = CreateBenchmarkRun(1);

            sut.Dispose();
            sut.Dispose(); // Second call should be idempotent

            Assert.True(sut.WasDisposed);
        }

        // ScenarioId: SCN-e1cff4b4
        [Fact]
        public void WithException_HappyPath()
        {
            var sut = CreateBenchmarkRun(1);
            var ex = new InvalidOperationException("test exception");

            sut.WithException(ex);

            Assert.True(sut.IsFaulted);
            Assert.Single(sut.Exceptions);
            Assert.Same(ex, sut.Exceptions[0]);
        }

        [Fact]
        public void WithException_MultipleExceptions_AllRecorded()
        {
            var sut = CreateBenchmarkRun(1);
            var ex1 = new InvalidOperationException("first");
            var ex2 = new ArgumentException("second");

            sut.WithException(ex1);
            sut.WithException(ex2);

            Assert.Equal(2, sut.Exceptions.Count);
            Assert.Contains(ex1, sut.Exceptions);
            Assert.Contains(ex2, sut.Exceptions);
        }

        // ScenarioId: SCN-1216f570
        [Fact]
        public void ToReport_HappyPath()
        {
            var measure = CreateMeasureBucket("testCounter");
            var trace = new Mock<IBenchmarkTrace>().Object;
            var sut = new BenchmarkRun(new List<MeasureBucket> { measure }, new List<Counter>(), trace);
            var elapsed = TimeSpan.FromMilliseconds(100);

            // Sample twice so report has delta
            sut.Sample(50L);
            sut.Sample(100L);

            BenchmarkRunReport report = sut.ToReport(elapsed);

            Assert.Equal(elapsed, report.Elapsed);
            Assert.NotNull(report.Metrics);
            Assert.Empty(report.Exceptions);
        }

        [Fact]
        public void ToReport_WithException_IsFaultedTrue()
        {
            var measure = CreateMeasureBucket("testCounter");
            var trace = new Mock<IBenchmarkTrace>().Object;
            var sut = new BenchmarkRun(new List<MeasureBucket> { measure }, new List<Counter>(), trace);
            var ex = new Exception("test");
            sut.WithException(ex);

            sut.Sample(50L);
            sut.Sample(100L);

            BenchmarkRunReport report = sut.ToReport(TimeSpan.FromMilliseconds(200));

            Assert.True(report.IsFaulted);
            Assert.Single(report.Exceptions);
        }

        [Fact]
        public void IsFaulted_InitiallyFalse()
        {
            var sut = CreateBenchmarkRun(1);

            Assert.False(sut.IsFaulted);
            Assert.Empty(sut.Exceptions);
        }

        [Fact]
        public void Context_IsInitialized()
        {
            var trace = new Mock<IBenchmarkTrace>().Object;
            var sut = new BenchmarkRun(new List<MeasureBucket>(), new List<Counter>(), trace);

            Assert.NotNull(sut.Context);
            Assert.Same(trace, sut.Context.Trace);
        }

        [Fact]
        public void Constructor_SetsPropertiesCorrectly()
        {
            var m1 = CreateMeasureBucket("c1");
            var m2 = CreateMeasureBucket("c2");
            var measures = new List<MeasureBucket> { m1, m2 };
            var trace = new Mock<IBenchmarkTrace>().Object;

            var sut = new BenchmarkRun(measures, new List<Counter>(), trace);

            Assert.Equal(2, sut.MeasureCount);
            Assert.Equal(2, sut.Measures.Count);
            Assert.False(sut.WasDisposed);
            Assert.False(sut.IsFaulted);
        }
    }
}
