// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Moq;
using NBench.Sdk;
using NBench.Collection;
using NBench.Collection.GarbageCollection;
using NBench.Metrics;
using NBench.Metrics.GarbageCollection;
using NBench.Reporting;

namespace NBench.Tests
{
    public class DefaultBenchmarkAssertionRunnerTests
    {
        private static BenchmarkSettings CreateMeasurementSettings(IEnumerable<IBenchmarkSetting> settings)
        {
            var settingsList = settings.ToList();
            var collectors = new Dictionary<MetricName, MetricsCollectorSelector>();
            foreach (var s in settingsList)
            {
                collectors[s.MetricName] = new GcCollectionsSelector();
            }

            return new BenchmarkSettings(
                TestMode.Measurement,
                RunMode.Iterations,
                3,
                1000,
                settingsList,
                collectors
            );
        }

        private static BenchmarkSettings CreateTestSettings(IEnumerable<IBenchmarkSetting> settings)
        {
            var settingsList = settings.ToList();
            var collectors = new Dictionary<MetricName, MetricsCollectorSelector>();
            foreach (var s in settingsList)
            {
                collectors[s.MetricName] = new GcCollectionsSelector();
            }

            return new BenchmarkSettings(
                TestMode.Test,
                RunMode.Iterations,
                3,
                1000,
                settingsList,
                collectors
            );
        }

        private static BenchmarkResults CreateBenchmarkResults(BenchmarkSettings settings,
            Dictionary<MetricName, double> metricValues)
        {
            var metricRunReports = metricValues.Select(kv =>
                new MetricRunReport(kv.Key, "ops", kv.Value, 1000)).ToList();

            var runReport = new BenchmarkRunReport(
                TimeSpan.FromSeconds(1),
                metricRunReports,
                new List<Exception>().AsReadOnly()
            );

            return new BenchmarkResults("TestBenchmark", settings, new List<BenchmarkRunReport> { runReport });
        }

        // ScenarioId: SCN-971385d7
        [Fact]
        public void RunAssertions_HappyPath()
        {
            var sut = DefaultBenchmarkAssertionRunner.Instance;
            var metricName = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            var assertion = new Assertion(MustBe.GreaterThanOrEqualTo, 0.0, null);
            var setting = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);

            var settings = CreateTestSettings(new[] { setting });
            var metricValues = new Dictionary<MetricName, double> { { metricName, 5.0 } };
            var results = CreateBenchmarkResults(settings, metricValues);

            var assertionResults = sut.RunAssertions(settings, results);

            Assert.NotNull(assertionResults);
            Assert.NotEmpty(assertionResults);
        }

        // ScenarioId: SCN-b1f26782
        [Fact]
        public void RunAssertions_If_Settings_TestMode_Measurement_True()
        {
            var sut = DefaultBenchmarkAssertionRunner.Instance;
            var metricName = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            var setting = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, Assertion.Empty);
            var settings = CreateMeasurementSettings(new[] { setting });

            var metricValues = new Dictionary<MetricName, double> { { metricName, 5.0 } };
            var results = CreateBenchmarkResults(settings, metricValues);

            var assertionResults = sut.RunAssertions(settings, results);

            Assert.NotNull(assertionResults);
            Assert.Empty(assertionResults);
        }

        // ScenarioId: SCN-f254d9fa
        [Fact]
        public void RunAssertions_If_Settings_TestMode_Measurement_False()
        {
            var sut = DefaultBenchmarkAssertionRunner.Instance;
            var metricName = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            var assertion = new Assertion(MustBe.GreaterThanOrEqualTo, 0.0, null);
            var setting = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);

            var settings = CreateTestSettings(new[] { setting });
            var metricValues = new Dictionary<MetricName, double> { { metricName, 5.0 } };
            var results = CreateBenchmarkResults(settings, metricValues);

            var assertionResults = sut.RunAssertions(settings, results);

            Assert.NotNull(assertionResults);
            Assert.NotEmpty(assertionResults);
            Assert.Single(assertionResults);
        }

        // ScenarioId: SCN-ea1f9ae6
        [Fact]
        public void RunAssertions_If_Setting_AssertionType_Throughput_True()
        {
            var sut = DefaultBenchmarkAssertionRunner.Instance;
            var metricName = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            var assertion = new Assertion(MustBe.GreaterThanOrEqualTo, 0.0, null);
            var setting = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Throughput, assertion);

            var settings = CreateTestSettings(new[] { setting });
            var metricValues = new Dictionary<MetricName, double> { { metricName, 5.0 } };
            var results = CreateBenchmarkResults(settings, metricValues);

            var assertionResults = sut.RunAssertions(settings, results);

            Assert.NotNull(assertionResults);
            Assert.Single(assertionResults);
            Assert.Equal(metricName, assertionResults[0].MetricName);
        }

        // ScenarioId: SCN-fd1ce800
        [Fact]
        public void RunAssertions_If_Setting_AssertionType_Throughput_False()
        {
            var sut = DefaultBenchmarkAssertionRunner.Instance;
            var metricName = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            var assertion = new Assertion(MustBe.GreaterThanOrEqualTo, 0.0, null);
            var setting = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, assertion);

            var settings = CreateTestSettings(new[] { setting });
            var metricValues = new Dictionary<MetricName, double> { { metricName, 5.0 } };
            var results = CreateBenchmarkResults(settings, metricValues);

            var assertionResults = sut.RunAssertions(settings, results);

            Assert.NotNull(assertionResults);
            Assert.Single(assertionResults);
            Assert.Equal(metricName, assertionResults[0].MetricName);
        }

        [Fact]
        public void RunAssertions_EmptyAssertion_FilteredOut()
        {
            var sut = DefaultBenchmarkAssertionRunner.Instance;
            var metricName = new GcMetricName(GcMetric.TotalCollections, GcGeneration.Gen0);
            var setting = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, Assertion.Empty);

            var settings = CreateTestSettings(new[] { setting });
            var metricValues = new Dictionary<MetricName, double> { { metricName, 5.0 } };
            var results = CreateBenchmarkResults(settings, metricValues);

            var assertionResults = sut.RunAssertions(settings, results);

            Assert.NotNull(assertionResults);
            Assert.Empty(assertionResults);
        }
    }
}
