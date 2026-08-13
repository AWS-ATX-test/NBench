// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using NBench;
using NBench.Collection;
using NBench.Metrics;
using NBench.Reporting;
using NBench.Sdk;
using Xunit;

namespace NBench.Tests
{
    public class NoOpBenchmarkOutputTests
    {
        private readonly NoOpBenchmarkOutput _sut = NoOpBenchmarkOutput.Instance;

        // ScenarioId: SCN-e4a9ad49
        [Fact]
        public void WriteLine_WithMessage_DoesNotThrow()
        {
            // NoOp — the method should complete silently
            _sut.WriteLine("any message");

            // Verify the singleton identity is preserved and the object remains valid
            Assert.Same(NoOpBenchmarkOutput.Instance, _sut);
            Assert.IsType<NoOpBenchmarkOutput>(_sut);
        }

        // ScenarioId: SCN-a4a1f2b3
        [Fact]
        public void Warning_WithMessage_DoesNotThrow()
        {
            _sut.Warning("a warning");

            Assert.Same(NoOpBenchmarkOutput.Instance, _sut);
            Assert.IsType<NoOpBenchmarkOutput>(_sut);
        }

        // ScenarioId: SCN-19e58426
        [Fact]
        public void Error_ExceptionString_DoesNotThrow()
        {
            var ex = new InvalidOperationException("test error");
            _sut.Error(ex, "error message");

            Assert.Same(NoOpBenchmarkOutput.Instance, _sut);
            Assert.IsType<NoOpBenchmarkOutput>(_sut);
        }

        // ScenarioId: SCN-2ab049ab
        [Fact]
        public void Error_String_DoesNotThrow()
        {
            _sut.Error("error message only");

            Assert.Same(NoOpBenchmarkOutput.Instance, _sut);
            Assert.IsType<NoOpBenchmarkOutput>(_sut);
        }

        // ScenarioId: SCN-3acd55d7
        [Fact]
        public void StartBenchmark_WithName_DoesNotThrow()
        {
            _sut.StartBenchmark("MyBenchmark");

            Assert.Same(NoOpBenchmarkOutput.Instance, _sut);
            Assert.IsType<NoOpBenchmarkOutput>(_sut);
        }

        // ScenarioId: SCN-6fa8b966
        [Fact]
        public void SkipBenchmark_WithName_DoesNotThrow()
        {
            _sut.SkipBenchmark("MyBenchmark");

            Assert.Same(NoOpBenchmarkOutput.Instance, _sut);
            Assert.IsType<NoOpBenchmarkOutput>(_sut);
        }

        // ScenarioId: SCN-15e0a890
        [Fact]
        public void FinishBenchmark_WithName_DoesNotThrow()
        {
            _sut.FinishBenchmark("MyBenchmark");

            Assert.Same(NoOpBenchmarkOutput.Instance, _sut);
            Assert.IsType<NoOpBenchmarkOutput>(_sut);
        }

        // ScenarioId: SCN-0869c2ef
        [Fact]
        public void WriteRun_WithReport_DoesNotThrow()
        {
            var report = new BenchmarkRunReport(TimeSpan.FromSeconds(1), new List<MetricRunReport>(), new List<Exception>());
            _sut.WriteRun(report, false);

            Assert.Same(NoOpBenchmarkOutput.Instance, _sut);
            Assert.IsType<NoOpBenchmarkOutput>(_sut);
        }

        // ScenarioId: SCN-d4c1210e
        [Fact]
        public void WriteBenchmark_WithResults_DoesNotThrow()
        {
            var settings = CreateSettings();
            var runs = new List<BenchmarkRunReport>();
            var data = new BenchmarkResults("TestBench", settings, runs);
            var results = new BenchmarkFinalResults(data, new List<AssertionResult>());

            _sut.WriteBenchmark(results);

            Assert.Same(NoOpBenchmarkOutput.Instance, _sut);
            Assert.IsType<NoOpBenchmarkOutput>(_sut);
        }

        // ScenarioId: SCN-1706a995
        [Fact]
        public void Error_BothOverloadsComplete_DoesNotThrow()
        {
            _sut.Error("string only error");
            _sut.Error(new Exception("ex"), "with exception");

            Assert.Same(NoOpBenchmarkOutput.Instance, _sut);
            Assert.IsType<NoOpBenchmarkOutput>(_sut);
        }

        [Fact]
        public void Instance_IsSingleton_ReturnsSameObject()
        {
            var instance1 = NoOpBenchmarkOutput.Instance;
            var instance2 = NoOpBenchmarkOutput.Instance;

            Assert.Same(instance1, instance2);
            Assert.IsType<NoOpBenchmarkOutput>(instance1);
        }

        [Fact]
        public void WriteRun_IsWarmupTrue_DoesNotThrow()
        {
            var report = new BenchmarkRunReport(TimeSpan.FromSeconds(1), new List<MetricRunReport>(), new List<Exception>());
            _sut.WriteRun(report, true);

            Assert.Same(NoOpBenchmarkOutput.Instance, _sut);
            Assert.IsType<NoOpBenchmarkOutput>(_sut);
        }

        private static BenchmarkSettings CreateSettings()
        {
            return new BenchmarkSettings(
                TestMode.Measurement,
                RunMode.Iterations,
                10,
                1000,
                new List<IBenchmarkSetting>(),
                new Dictionary<MetricName, MetricsCollectorSelector>());
        }
    }
}
