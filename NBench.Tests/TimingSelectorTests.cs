// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using Xunit;
using NBench.Collection.Timing;
using NBench.Metrics.Timing;
using NBench.Sdk;
using NBench.Collection;

namespace NBench.Tests
{
    public class TimingSelectorTests
    {
        private static TimingBenchmarkSetting CreateTimingSetting()
        {
            return new TimingBenchmarkSetting(
                TimingMetricName.Default,
                Assertion.Empty);
        }

        private static WarmupData DefaultWarmup => new WarmupData(1000L, 10L);

        // ScenarioId: SCN-ee7877cd
        [Fact]
        public void Create_HappyPath_ReturnsTimingCollector()
        {
            var selector = new TimingSelector();
            var setting = CreateTimingSetting();
            var warmup = DefaultWarmup;

            var result = selector.Create(RunMode.Throughput, warmup, setting);

            Assert.NotNull(result);
            Assert.IsType<TimingCollector>(result);
        }

        [Fact]
        public void Create_ReturnsTimingCollectorWithCorrectName()
        {
            var selector = new TimingSelector();
            var timingName = new TimingMetricName("MyMetric");
            var setting = new TimingBenchmarkSetting(timingName, Assertion.Empty);
            var warmup = DefaultWarmup;

            var result = selector.Create(RunMode.Throughput, warmup, setting);

            Assert.NotNull(result);
            Assert.Equal(timingName, result.Name);
        }

        [Fact]
        public void DefaultConstructor_HasDefaultTimingMetricName()
        {
            var selector = new TimingSelector();

            Assert.NotNull(selector.Name);
            Assert.Equal(TimingMetricName.Default, selector.Name);
        }

        [Fact]
        public void Create_WithIterationsRunMode_ReturnsTimingCollector()
        {
            var selector = new TimingSelector();
            var setting = CreateTimingSetting();
            var warmup = DefaultWarmup;

            var result = selector.Create(RunMode.Iterations, warmup, setting);

            Assert.NotNull(result);
            Assert.IsType<TimingCollector>(result);
        }

        [Fact]
        public void Create_ReturnedCollector_HasCorrectUnitName()
        {
            var selector = new TimingSelector();
            var setting = CreateTimingSetting();
            var warmup = DefaultWarmup;

            var result = selector.Create(RunMode.Throughput, warmup, setting);

            Assert.NotNull(result);
            Assert.NotNull(result.UnitName);
            Assert.Equal(MetricNames.TimingUnits, result.UnitName);
        }
    }
}
