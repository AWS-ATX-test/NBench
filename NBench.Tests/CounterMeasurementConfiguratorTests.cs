// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Linq;
using NBench.Collection.Counters;
using NBench.Metrics;
using NBench.Metrics.Counters;
using NBench.Sdk;
using Xunit;

namespace NBench.Tests
{
    public class CounterMeasurementConfiguratorTests
    {
        private readonly CounterMeasurementConfigurator _sut = new CounterMeasurementConfigurator();

        // ScenarioId: SCN-d52a6f04
        [Fact]
        public void GetBenchmarkSettings_HappyPath()
        {
            var attr = new CounterMeasurementAttribute("testCounter");

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.NotNull(result);
            Assert.Single(result);
            var setting = result[0] as CounterBenchmarkSetting;
            Assert.NotNull(setting);
        }

        // ScenarioId: SCN-024e8cda
        [Fact]
        public void GetBenchmarkSettings_IfThroughputAssertionNotNull_True()
        {
            // CounterThroughputAssertionAttribute IS a CounterMeasurementAttribute
            var attr = new CounterThroughputAssertionAttribute("testCounter", MustBe.GreaterThan, 500.0);

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.NotNull(result);
            Assert.Single(result);
            var setting = result[0] as CounterBenchmarkSetting;
            Assert.NotNull(setting);
            Assert.Equal(AssertionType.Throughput, setting.AssertionType);
        }

        // ScenarioId: SCN-69b1a8af
        [Fact]
        public void GetBenchmarkSettings_IfThroughputAssertionNotNull_False_BaseAttributeUsed()
        {
            // Plain CounterMeasurementAttribute is not a CounterThroughputAssertionAttribute
            var attr = new CounterMeasurementAttribute("testCounter");

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.NotNull(result);
            Assert.Single(result);
            var setting = result[0] as CounterBenchmarkSetting;
            Assert.NotNull(setting);
            // Should not be Throughput (it's the false branch)
            Assert.Equal(AssertionType.Total, setting.AssertionType);
        }

        // ScenarioId: SCN-cc6c24bd
        [Fact]
        public void GetBenchmarkSettings_IfTotalAssertionNotNull_True()
        {
            // CounterTotalAssertionAttribute IS a CounterMeasurementAttribute but NOT a throughput assertion
            var attr = new CounterTotalAssertionAttribute("testCounter", MustBe.GreaterThan, 1000.0);

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.NotNull(result);
            Assert.Single(result);
            var setting = result[0] as CounterBenchmarkSetting;
            Assert.NotNull(setting);
            Assert.Equal(AssertionType.Total, setting.AssertionType);
        }

        // ScenarioId: SCN-8fadf7af
        [Fact]
        public void GetBenchmarkSettings_IfTotalAssertionNotNull_False_EmptyAssertionUsed()
        {
            // Plain CounterMeasurementAttribute - not throughput, not total
            var attr = new CounterMeasurementAttribute("testCounter");

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.NotNull(result);
            Assert.Single(result);
            var setting = result[0] as CounterBenchmarkSetting;
            Assert.NotNull(setting);
            // Empty assertion is used
            Assert.Equal(Assertion.Empty, setting.Assertion);
        }

        // ScenarioId: SCN-1184f50a
        [Fact]
        public void GetName_HappyPath()
        {
            var attr = new CounterMeasurementAttribute("testCounter");

            MetricName result = _sut.GetName(attr);

            Assert.NotNull(result);
            Assert.IsType<CounterMetricName>(result);
        }

        [Fact]
        public void GetName_ReturnsCustomCounterMetricName()
        {
            var attr = new CounterMeasurementAttribute("anyCounter");

            MetricName result = _sut.GetName(attr);

            Assert.NotNull(result);
            Assert.Equal(NBench.Collection.MetricNames.CustomCounter, result);
        }

        // ScenarioId: SCN-99a32ef1
        [Fact]
        public void GetMetricsProvider_HappyPath()
        {
            var attr = new CounterMeasurementAttribute("testCounter");

            var result = _sut.GetMetricsProvider(attr);

            Assert.NotNull(result);
            Assert.IsType<CounterSelector>(result);
        }

        [Fact]
        public void GetMetricsProvider_ReturnsSameStaticInstance()
        {
            var attr = new CounterMeasurementAttribute("testCounter");

            var result = _sut.GetMetricsProvider(attr);

            Assert.NotNull(result);
            Assert.Same(CounterMeasurementConfigurator.Selector, result);
        }

        [Fact]
        public void GetBenchmarkSettings_ThroughputAssertion_SetsCorrectCounterName()
        {
            var attr = new CounterThroughputAssertionAttribute("specialCounter", MustBe.GreaterThan, 100.0);

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.Single(result);
            var setting = (CounterBenchmarkSetting)result[0];
            Assert.Equal("specialCounter", setting.CounterName.CounterName);
            Assert.Equal(AssertionType.Throughput, setting.AssertionType);
        }

        [Fact]
        public void GetBenchmarkSettings_TotalAssertion_SetsCorrectCounterName()
        {
            var attr = new CounterTotalAssertionAttribute("totalCounter", MustBe.GreaterThanOrEqualTo, 500.0);

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.Single(result);
            var setting = (CounterBenchmarkSetting)result[0];
            Assert.Equal("totalCounter", setting.CounterName.CounterName);
            Assert.Equal(AssertionType.Total, setting.AssertionType);
        }
    }
}
