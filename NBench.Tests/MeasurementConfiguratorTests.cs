// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Reflection;
using Xunit;
using NBench.Sdk;
using NBench.Collection;
using NBench.Collection.GarbageCollection;
using NBench.Metrics;
using NBench.Metrics.GarbageCollection;

namespace NBench.Tests
{
    // ---- Concrete implementation of MeasurementConfigurator<T> for testing ----
    public class TestGcConfigurator : MeasurementConfigurator<GcMeasurementAttribute>
    {
        public static readonly GcCollectionsSelector TestSelector = new GcCollectionsSelector();

        public override MetricName GetName(GcMeasurementAttribute instance)
        {
            return new GcMetricName(instance.Metric, instance.Generation);
        }

        public override MetricsCollectorSelector GetMetricsProvider(GcMeasurementAttribute instance)
        {
            return TestSelector;
        }

        public override IEnumerable<IBenchmarkSetting> GetBenchmarkSettings(GcMeasurementAttribute instance)
        {
            return new[]
            {
                (IBenchmarkSetting)new GcBenchmarkSetting(instance.Metric, instance.Generation, AssertionType.Total, Assertion.Empty)
            };
        }
    }

    public class EmptyConfiguratorTests
    {
        // ScenarioId: SCN-33158e4a
        [Fact]
        public void GetMetricsProvider_HappyPath_ThrowsNotImplementedException()
        {
            var sut = MeasurementConfigurator.EmptyConfigurator.Instance;
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);

            Assert.NotNull(sut);
            // EmptyConfigurator always throws NotImplementedException - that IS its implementation
            Assert.Throws<NotImplementedException>(() => sut.GetMetricsProvider(attr));
        }

        // ScenarioId: SCN-bf8878df
        [Fact]
        public void GetMetricsProvider_Throw_New_NotImplementedException()
        {
            var sut = MeasurementConfigurator.EmptyConfigurator.Instance;
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);

            var ex = Assert.Throws<NotImplementedException>(() => sut.GetMetricsProvider(attr));
            Assert.NotNull(ex);
            Assert.IsType<NotImplementedException>(ex);
        }

        // ScenarioId: SCN-80714ff1
        [Fact]
        public void GetBenchmarkSettings_HappyPath_ThrowsNotImplementedException()
        {
            var sut = MeasurementConfigurator.EmptyConfigurator.Instance;
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);

            Assert.NotNull(sut);
            // Call via IMeasurementConfigurator interface (explicit implementation)
            IMeasurementConfigurator iface = sut;
            Assert.Throws<NotImplementedException>(() => iface.GetBenchmarkSettings(attr));
        }

        // ScenarioId: SCN-0c14d0dc
        [Fact]
        public void GetBenchmarkSettings_Throw_New_NotImplementedException()
        {
            var sut = MeasurementConfigurator.EmptyConfigurator.Instance;
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);

            IMeasurementConfigurator iface = sut;
            var ex = Assert.Throws<NotImplementedException>(() => iface.GetBenchmarkSettings(attr));
            Assert.NotNull(ex);
            Assert.IsType<NotImplementedException>(ex);
        }

        [Fact]
        public void EmptyConfigurator_IsSingleton_AndNotNull()
        {
            Assert.NotNull(MeasurementConfigurator.EmptyConfigurator.Instance);
            Assert.Same(
                MeasurementConfigurator.EmptyConfigurator.Instance,
                MeasurementConfigurator.EmptyConfigurator.Instance
            );
        }

        [Fact]
        public void EmptyConfigurator_MeasurementType_IsNull()
        {
            var sut = MeasurementConfigurator.EmptyConfigurator.Instance;
            Assert.Null(sut.MeasurementType);
            Assert.Null(sut.MeasurementTypeInfo);
        }
    }

    public class MeasurementConfiguratorTests
    {
        private readonly TestGcConfigurator _sut = new TestGcConfigurator();

        // ScenarioId: SCN-462da9f7
        [Fact]
        public void GetMetricsProvider_HappyPath()
        {
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);
            var result = _sut.GetMetricsProvider((MeasurementAttribute)attr);

            Assert.NotNull(result);
            Assert.IsType<GcCollectionsSelector>(result);
        }

        // ScenarioId: SCN-d2ca6cda
        [Fact]
        public void GetMetricsProvider_If_TargetAttribute_Null_True()
        {
            // Passes a wrong MeasurementAttribute subtype so "instance as T" (where T=GcMeasurementAttribute) yields null
            var wrongAttr = new Moq.Mock<MeasurementAttribute>().Object;
            var ex = Assert.Throws<NotSupportedException>(() => _sut.GetMetricsProvider(wrongAttr));
            Assert.NotNull(ex.Message);
            Assert.Contains("is not supported by", ex.Message);
        }

        // ScenarioId: SCN-f1a7c3d5
        [Fact]
        public void GetMetricsProvider_If_TargetAttribute_Null_False()
        {
            // Passes the correct type so "instance as T" succeeds
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);
            var result = _sut.GetMetricsProvider((MeasurementAttribute)attr);

            Assert.NotNull(result);
            Assert.Same(TestGcConfigurator.TestSelector, result);
        }

        // ScenarioId: SCN-e423dc07
        [Fact]
        public void GetMetricsProvider_Throw_New_NotSupportedException()
        {
            var wrongAttr = new Moq.Mock<MeasurementAttribute>().Object;
            var ex = Assert.Throws<NotSupportedException>(() => _sut.GetMetricsProvider(wrongAttr));
            Assert.NotNull(ex.Message);
            Assert.Contains(wrongAttr.GetType().ToString(), ex.Message);
            Assert.Contains(_sut.GetType().ToString(), ex.Message);
        }

        // ScenarioId: SCN-9fb5e000
        [Fact]
        public void GetBenchmarkSettings_HappyPath()
        {
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);
            var results = _sut.GetBenchmarkSettings((MeasurementAttribute)attr);

            Assert.NotNull(results);
            var list = new List<IBenchmarkSetting>(results);
            Assert.NotEmpty(list);
        }

        // ScenarioId: SCN-4fa3d900
        [Fact]
        public void GetBenchmarkSettings_If_TargetAttribute_Null_True()
        {
            var wrongAttr = new Moq.Mock<MeasurementAttribute>().Object;
            var ex = Assert.Throws<NotSupportedException>(() => _sut.GetBenchmarkSettings(wrongAttr));
            Assert.NotNull(ex.Message);
            Assert.Contains("is not supported by", ex.Message);
        }

        // ScenarioId: SCN-167d15f2
        [Fact]
        public void GetBenchmarkSettings_If_TargetAttribute_Null_False()
        {
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);
            var results = _sut.GetBenchmarkSettings((MeasurementAttribute)attr);

            Assert.NotNull(results);
            var list = new List<IBenchmarkSetting>(results);
            Assert.Single(list);
        }

        // ScenarioId: SCN-e19dd7c6
        [Fact]
        public void GetBenchmarkSettings_Throw_New_NotSupportedException()
        {
            var wrongAttr = new Moq.Mock<MeasurementAttribute>().Object;
            var ex = Assert.Throws<NotSupportedException>(() => _sut.GetBenchmarkSettings(wrongAttr));
            Assert.NotNull(ex.Message);
            Assert.Contains(wrongAttr.GetType().ToString(), ex.Message);
            Assert.Contains(_sut.GetType().ToString(), ex.Message);
        }

        // ScenarioId: SCN-d0dcdf3b
        [Fact]
        public void IsValidConfigurator_HappyPath()
        {
            var result = MeasurementConfigurator.IsValidConfigurator(typeof(TestGcConfigurator));
            Assert.True(result);

            var emptyResult = MeasurementConfigurator.IsValidConfigurator(MeasurementConfigurator.EmptyConfiguratorType);
            Assert.False(emptyResult);
        }

        [Fact]
        public void IsValidConfigurator_Null_ReturnsFalse()
        {
            var result = MeasurementConfigurator.IsValidConfigurator(null);
            Assert.False(result);
        }

        [Fact]
        public void IsValidConfigurator_NonConfigurator_ReturnsFalse()
        {
            var result = MeasurementConfigurator.IsValidConfigurator(typeof(string));
            Assert.False(result);
        }

        // ScenarioId: SCN-f977d661
        [Fact]
        public void GetName_HappyPath()
        {
            var attr = new GcMeasurementAttribute(GcMetric.TotalCollections, GcGeneration.Gen0);
            var name = _sut.GetName(attr);

            Assert.NotNull(name);
            Assert.IsType<GcMetricName>(name);
            var gcName = (GcMetricName)name;
            Assert.Equal(GcMetric.TotalCollections, gcName.Metric);
            Assert.Equal(GcGeneration.Gen0, gcName.Generation);
        }

        [Fact]
        public void MeasurementType_ReturnsCorrectType()
        {
            Assert.Equal(typeof(GcMeasurementAttribute), _sut.MeasurementType);
            Assert.Equal(typeof(GcMeasurementAttribute).GetTypeInfo(), _sut.MeasurementTypeInfo);
        }
    }
}
