// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using Xunit;
using NBench.Collection.GarbageCollection;
using NBench.Metrics.GarbageCollection;
using NBench.Sdk;
using NBench.Collection;

namespace NBench.Tests
{
    public class GcCollectionsSelectorTests
    {
        private static GcBenchmarkSetting CreateSetting(GcGeneration generation)
        {
            return new GcBenchmarkSetting(
                GcMetric.TotalCollections,
                generation,
                AssertionType.Total,
                Assertion.Empty);
        }

        private static WarmupData DefaultWarmup => new WarmupData(1000L, 10L);

        // ScenarioId: SCN-679b7408
        [Fact]
        public void Create_HappyPath_ReturnsGcCollectionsPerGenerationCollector()
        {
            var selector = new GcCollectionsSelector();
            var setting = CreateSetting(GcGeneration.Gen0);
            var warmup = DefaultWarmup;

            var result = selector.Create(RunMode.Throughput, warmup, setting);

            Assert.NotNull(result);
            Assert.IsType<GcCollectionsPerGenerationCollector>(result);
        }

        // ScenarioId: SCN-3c87f3b8
        [Fact]
        public void Create_IfGcSettingGenerationAllGc_True_ThrowsInvalidOperationException()
        {
            // When Generation == AllGc, the true branch throws
            var selector = new GcCollectionsSelector();
            var setting = CreateSetting(GcGeneration.AllGc);
            var warmup = DefaultWarmup;

            var ex = Assert.Throws<InvalidOperationException>(() =>
                selector.Create(RunMode.Throughput, warmup, setting));

            // Verify exception contains the generation name
            Assert.Contains("AllGc", ex.Message);
        }

        // ScenarioId: SCN-ae52075b
        [Fact]
        public void Create_IfGcSettingGenerationAllGc_False_ReturnsCollector()
        {
            // When Generation != AllGc, the false branch returns a collector
            var selector = new GcCollectionsSelector();
            var setting = CreateSetting(GcGeneration.Gen1);
            var warmup = DefaultWarmup;

            var result = selector.Create(RunMode.Throughput, warmup, setting);

            Assert.NotNull(result);
            Assert.IsType<GcCollectionsPerGenerationCollector>(result);
        }

        // ScenarioId: SCN-505e51f6
        [Fact]
        public void Create_AllGcGeneration_ThrowsInvalidOperationExceptionWithCorrectMessage()
        {
            var selector = new GcCollectionsSelector();
            var setting = CreateSetting(GcGeneration.AllGc);
            var warmup = DefaultWarmup;

            var ex = Assert.Throws<InvalidOperationException>(() =>
                selector.Create(RunMode.Throughput, warmup, setting));

            Assert.NotNull(ex.Message);
            Assert.Contains("is not supported by this collector", ex.Message);
        }

        [Fact]
        public void Create_Gen0Setting_ReturnsCollectorWithGen0Generation()
        {
            var selector = new GcCollectionsSelector();
            var setting = CreateSetting(GcGeneration.Gen0);
            var warmup = DefaultWarmup;

            var result = selector.Create(RunMode.Throughput, warmup, setting) as GcCollectionsPerGenerationCollector;

            Assert.NotNull(result);
            Assert.Equal((int)GcGeneration.Gen0, result.Generation);
        }

        [Fact]
        public void Create_Gen2Setting_ReturnsCollectorWithGen2Generation()
        {
            var selector = new GcCollectionsSelector();
            var setting = CreateSetting(GcGeneration.Gen2);
            var warmup = DefaultWarmup;

            var result = selector.Create(RunMode.Throughput, warmup, setting) as GcCollectionsPerGenerationCollector;

            Assert.NotNull(result);
            Assert.Equal((int)GcGeneration.Gen2, result.Generation);
        }

        [Fact]
        public void GcCollectionsSelector_DefaultConstructor_HasGcCollectionsName()
        {
            var selector = new GcCollectionsSelector();

            Assert.NotNull(selector.Name);
            Assert.NotNull(selector.GcMetricName);
            Assert.Equal(GcMetric.TotalCollections, selector.GcMetricName.Metric);
        }

        [Fact]
        public void Create_IterationsRunMode_ReturnsCollector()
        {
            var selector = new GcCollectionsSelector();
            var setting = CreateSetting(GcGeneration.Gen1);
            var warmup = DefaultWarmup;

            var result = selector.Create(RunMode.Iterations, warmup, setting);

            Assert.NotNull(result);
            Assert.IsType<GcCollectionsPerGenerationCollector>(result);
        }
    }
}
