// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Linq;
using NBench.Collection.Memory;
using NBench.Metrics.Memory;
using NBench.Sdk;
using Xunit;

namespace NBench.Tests
{
    public class MemoryMeasurementConfiguratorTests
    {
        private readonly MemoryMeasurementConfigurator _sut = new MemoryMeasurementConfigurator();

        // ScenarioId: SCN-07a9f321
        [Fact]
        public void getmetricsprovider_happy_path()
        {
            var attribute = new MemoryMeasurementAttribute(MemoryMetric.TotalBytesAllocated);

            var result = _sut.GetMetricsProvider(attribute);

            Assert.NotNull(result);
            Assert.IsType<TotalMemorySelector>(result);
        }

        // ScenarioId: SCN-49ab57d7
        [Fact]
        public void getmetricsprovider_if_instance_metric_memorymetric_totalbytesallocated_true()
        {
            var attribute = new MemoryMeasurementAttribute(MemoryMetric.TotalBytesAllocated);

            var result = _sut.GetMetricsProvider(attribute);

            Assert.NotNull(result);
            // Should return TotalMemorySelector when metric is TotalBytesAllocated
            Assert.Same(MemoryMeasurementConfigurator.TotalMemorySelector, result);
        }

        // ScenarioId: SCN-5d55b13a
        [Fact]
        public void getmetricsprovider_if_instance_metric_memorymetric_totalbytesallocated_false()
        {
            // MemoryMetric only has TotalBytesAllocated, so the false branch means
            // no such enum member exists — we simulate by casting an invalid value
            // This is the error path test (NotSupportedException), covered separately.
            // The false branch is reached when an unsupported metric value is used.
            // Since the enum has only one value, we cast to create an unsupported value.
            var attribute = new MemoryMeasurementAttribute((MemoryMetric)999);

            // The false branch should throw NotSupportedException
            Assert.Throws<NotSupportedException>(() => _sut.GetMetricsProvider(attribute));
        }

        // ScenarioId: SCN-ec1b8753
        [Fact]
        public void getmetricsprovider_throw_new_notsupportedexception_memorymeasurementconfigurato()
        {
            var attribute = new MemoryMeasurementAttribute((MemoryMetric)999);

            var ex = Assert.Throws<NotSupportedException>(() => _sut.GetMetricsProvider(attribute));

            Assert.NotNull(ex.Message);
            Assert.Contains("MemoryMeasurementConfigurator", ex.Message);
        }

        // ScenarioId: SCN-aba130f9
        [Fact]
        public void getbenchmarksettings_happy_path()
        {
            var attribute = new MemoryMeasurementAttribute(MemoryMetric.TotalBytesAllocated);

            var result = _sut.GetBenchmarkSettings(attribute).ToList();

            Assert.NotNull(result);
            Assert.Single(result);
            var setting = Assert.IsType<MemoryBenchmarkSetting>(result[0]);
            Assert.Equal(MemoryMetric.TotalBytesAllocated, setting.Metric);
        }

        // ScenarioId: SCN-8600e581
        [Fact]
        public void getbenchmarksettings_if_assertion_null_true()
        {
            // assertion != null is TRUE when instance is MemoryAssertionAttribute
            var attribute = new MemoryAssertionAttribute(MemoryMetric.TotalBytesAllocated, MustBe.LessThanOrEqualTo, 1000.0);

            var result = _sut.GetBenchmarkSettings(attribute).ToList();

            Assert.Single(result);
            var setting = Assert.IsType<MemoryBenchmarkSetting>(result[0]);
            // Assertion should NOT be empty — it should have the condition from the attribute
            Assert.Equal(MustBe.LessThanOrEqualTo, setting.Assertion.Condition);
            Assert.Equal(1000.0, setting.Assertion.Value);
        }

        // ScenarioId: SCN-a6265c67
        [Fact]
        public void getbenchmarksettings_if_assertion_null_false()
        {
            // assertion != null is FALSE when instance is just MemoryMeasurementAttribute (not assertion)
            var attribute = new MemoryMeasurementAttribute(MemoryMetric.TotalBytesAllocated);

            var result = _sut.GetBenchmarkSettings(attribute).ToList();

            Assert.Single(result);
            var setting = Assert.IsType<MemoryBenchmarkSetting>(result[0]);
            // Should have Assertion.Empty (no assertion configured)
            Assert.Equal(Assertion.Empty, setting.Assertion);
        }

        // ScenarioId: SCN-6d996586
        [Fact]
        public void getname_happy_path()
        {
            var attribute = new MemoryMeasurementAttribute(MemoryMetric.TotalBytesAllocated);

            var result = _sut.GetName(attribute);

            Assert.NotNull(result);
            var memName = Assert.IsType<MemoryMetricName>(result);
            Assert.Equal(MemoryMetric.TotalBytesAllocated, memName.Metric);
        }

        [Fact]
        public void GetBenchmarkSettings_WithMaxAverageBytes_SetsMaxValue()
        {
            var attribute = new MemoryAssertionAttribute(MemoryMetric.TotalBytesAllocated, MustBe.Between, 100.0)
            {
                MaxAverageBytes = 500.0
            };

            var result = _sut.GetBenchmarkSettings(attribute).ToList();

            Assert.Single(result);
            var setting = Assert.IsType<MemoryBenchmarkSetting>(result[0]);
            Assert.Equal(MustBe.Between, setting.Assertion.Condition);
            Assert.Equal(100.0, setting.Assertion.Value);
            Assert.Equal(500.0, setting.Assertion.MaxValue);
        }
    }
}
