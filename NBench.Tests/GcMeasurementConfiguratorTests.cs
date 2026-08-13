// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Linq;
using NBench.Collection.GarbageCollection;
using NBench.Metrics;
using NBench.Metrics.GarbageCollection;
using NBench.Sdk;
using NBench.Sys;
using Xunit;

namespace NBench.Tests
{
    public class GcMeasurementConfiguratorTests
    {
        private readonly GcMeasurementConfigurator _sut = new GcMeasurementConfigurator();

        // ScenarioId: SCN-68c58827
        [Fact]
        public void GetBenchmarkSettings_HappyPath()
        {
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.NotNull(result);
            Assert.Single(result);
            var setting = result[0] as GcBenchmarkSetting;
            Assert.NotNull(setting);
        }

        // ScenarioId: SCN-0ec9f851
        [Fact]
        public void GetBenchmarkSettings_IfInstanceGenerationAllGc_True()
        {
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.AllGc);

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.NotNull(result);
            // AllGc should produce one setting per generation (0..MaxGcGeneration)
            int expectedCount = SysInfo.Instance.MaxGcGeneration + 1;
            Assert.Equal(expectedCount, result.Count);
            // Each setting is a GcBenchmarkSetting with different generation
            for (int i = 0; i <= SysInfo.Instance.MaxGcGeneration; i++)
            {
                var setting = result[i] as GcBenchmarkSetting;
                Assert.NotNull(setting);
                Assert.Equal((GcGeneration)i, setting.Generation);
            }
        }

        // ScenarioId: SCN-9110f9da
        [Fact]
        public void GetBenchmarkSettings_IfInstanceGenerationAllGc_False()
        {
            // Gen0 is not AllGc - should return exactly one setting
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.NotNull(result);
            Assert.Single(result);
            var setting = (GcBenchmarkSetting)result[0];
            Assert.Equal(GcGeneration.Gen0, setting.Generation);
        }

        // ScenarioId: SCN-e784f67a
        [Fact(Skip = "SysInfo.MaxGcGeneration cannot be set to -1 in a real runtime; AllGc loop always runs at least once")]
        public void GetBenchmarkSettings_ForLoopZeroIterations()
        {
            // The loop `for (var i = 0; i <= SysInfo.Instance.MaxGcGeneration; i++)` only runs zero iterations
            // if MaxGcGeneration < 0, which is not possible in the .NET runtime.
            // This scenario cannot be exercised without replacing SysInfo.Instance.
            // Covered by the comment rather than a live assertion.
        }

        // ScenarioId: SCN-a9fa0783
        [Fact]
        public void GetName_HappyPath()
        {
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);

            MetricName result = _sut.GetName(attr);

            Assert.NotNull(result);
            Assert.IsType<GcMetricName>(result);
            var gcName = (GcMetricName)result;
            Assert.Equal(GcMetric.TotalCollections, gcName.Metric);
        }

        [Fact]
        public void GetName_ReturnsCorrectGenerationInName()
        {
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen2);

            MetricName result = _sut.GetName(attr);

            var gcName = (GcMetricName)result;
            Assert.Equal(GcGeneration.Gen2, gcName.Generation);
            Assert.Equal(GcMetric.TotalCollections, gcName.Metric);
        }

        // ScenarioId: SCN-76bc1dcc
        [Fact]
        public void GetMetricsProvider_HappyPath()
        {
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);

            var result = _sut.GetMetricsProvider(attr);

            Assert.NotNull(result);
            Assert.IsType<GcCollectionsSelector>(result);
        }

        [Fact]
        public void GetMetricsProvider_ReturnsSameStaticInstance()
        {
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);

            var result = _sut.GetMetricsProvider(attr);

            Assert.NotNull(result);
            Assert.Same(GcMeasurementConfigurator.Selector, result);
        }

        [Fact]
        public void GetBenchmarkSettings_ThroughputAssertion_SetsThroughputAssertionType()
        {
            var attr = new GcThroughputAssertionAttribute(GcMetric.TotalCollections, GcGeneration.Gen0, MustBe.GreaterThan, 50.0);

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.Single(result);
            var setting = (GcBenchmarkSetting)result[0];
            Assert.Equal(AssertionType.Throughput, setting.AssertionType);
            Assert.Equal(GcGeneration.Gen0, setting.Generation);
        }

        [Fact]
        public void GetBenchmarkSettings_TotalAssertion_SetsTotalAssertionType()
        {
            var attr = new GcTotalAssertionAttribute(GcMetric.TotalCollections, GcGeneration.Gen1, MustBe.LessThan, 5.0);

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.Single(result);
            var setting = (GcBenchmarkSetting)result[0];
            Assert.Equal(AssertionType.Total, setting.AssertionType);
            Assert.Equal(GcGeneration.Gen1, setting.Generation);
        }

        [Fact]
        public void GetBenchmarkSettings_PlainAttribute_UsesEmptyAssertion()
        {
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen2);

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            Assert.Single(result);
            var setting = (GcBenchmarkSetting)result[0];
            Assert.Equal(Assertion.Empty, setting.Assertion);
            Assert.Equal(GcGeneration.Gen2, setting.Generation);
        }

        [Fact]
        public void GetBenchmarkSettings_AllGc_WithThroughputAssertion_ProducesMultipleSettings()
        {
            var attr = new GcThroughputAssertionAttribute(GcMetric.TotalCollections, GcGeneration.AllGc, MustBe.GreaterThan, 5.0);

            var result = _sut.GetBenchmarkSettings(attr).ToList();

            int expectedCount = SysInfo.Instance.MaxGcGeneration + 1;
            Assert.Equal(expectedCount, result.Count);
            foreach (var item in result)
            {
                var setting = (GcBenchmarkSetting)item;
                Assert.Equal(AssertionType.Throughput, setting.AssertionType);
            }
        }
    }
}
