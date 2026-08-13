// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using Moq;
using NBench;
using NBench.Collection;
using NBench.Metrics;
using NBench.Reporting;
using NBench.Sdk;
using Xunit;

namespace NBench.Tests
{
    public class CompositeBenchmarkOutputTests
    {
        private readonly Mock<IBenchmarkOutput> _output1;
        private readonly Mock<IBenchmarkOutput> _output2;
        private readonly CompositeBenchmarkOutput _sut;

        public CompositeBenchmarkOutputTests()
        {
            _output1 = new Mock<IBenchmarkOutput>(MockBehavior.Strict);
            _output2 = new Mock<IBenchmarkOutput>(MockBehavior.Strict);
            _sut = new CompositeBenchmarkOutput(_output1.Object, _output2.Object);
        }

        // ScenarioId: SCN-acc3ab9d
        [Fact]
        public void WriteLine_WithMessage_ForwardsToAllOutputs()
        {
            var message = "test message";
            _output1.Setup(o => o.WriteLine(message));
            _output2.Setup(o => o.WriteLine(message));

            _sut.WriteLine(message);

            _output1.Verify(o => o.WriteLine(It.Is<string>(s => s == message)), Times.Once);
            _output2.Verify(o => o.WriteLine(It.Is<string>(s => s == message)), Times.Once);
        }

        // ScenarioId: SCN-1bf2281d
        [Fact]
        public void Warning_WithMessage_ForwardsToAllOutputs()
        {
            var message = "warning message";
            _output1.Setup(o => o.Warning(message));
            _output2.Setup(o => o.Warning(message));

            _sut.Warning(message);

            _output1.Verify(o => o.Warning(It.Is<string>(s => s == message)), Times.Once);
            _output2.Verify(o => o.Warning(It.Is<string>(s => s == message)), Times.Once);
        }

        // ScenarioId: SCN-85adfbf2
        [Fact]
        public void Error_ExceptionString_ForwardsToAllOutputs()
        {
            var ex = new InvalidOperationException("boom");
            var message = "error message";
            _output1.Setup(o => o.Error(ex, message));
            _output2.Setup(o => o.Error(ex, message));

            _sut.Error(ex, message);

            _output1.Verify(o => o.Error(It.Is<Exception>(e => e == ex), It.Is<string>(s => s == message)), Times.Once);
            _output2.Verify(o => o.Error(It.Is<Exception>(e => e == ex), It.Is<string>(s => s == message)), Times.Once);
        }

        // ScenarioId: SCN-378a06ba
        [Fact]
        public void Error_String_ForwardsToAllOutputs()
        {
            var message = "error string";
            _output1.Setup(o => o.Error(message));
            _output2.Setup(o => o.Error(message));

            _sut.Error(message);

            _output1.Verify(o => o.Error(It.Is<string>(s => s == message)), Times.Once);
            _output2.Verify(o => o.Error(It.Is<string>(s => s == message)), Times.Once);
        }

        // ScenarioId: SCN-01fa3f1f
        [Fact]
        public void StartBenchmark_WithName_ForwardsToAllOutputs()
        {
            var benchmarkName = "MyBenchmark";
            _output1.Setup(o => o.StartBenchmark(benchmarkName));
            _output2.Setup(o => o.StartBenchmark(benchmarkName));

            _sut.StartBenchmark(benchmarkName);

            _output1.Verify(o => o.StartBenchmark(It.Is<string>(s => s == benchmarkName)), Times.Once);
            _output2.Verify(o => o.StartBenchmark(It.Is<string>(s => s == benchmarkName)), Times.Once);
        }

        // ScenarioId: SCN-079750cc
        [Fact]
        public void SkipBenchmark_WithName_ForwardsToAllOutputs()
        {
            var benchmarkName = "MyBenchmark";
            _output1.Setup(o => o.SkipBenchmark(benchmarkName));
            _output2.Setup(o => o.SkipBenchmark(benchmarkName));

            _sut.SkipBenchmark(benchmarkName);

            _output1.Verify(o => o.SkipBenchmark(It.Is<string>(s => s == benchmarkName)), Times.Once);
            _output2.Verify(o => o.SkipBenchmark(It.Is<string>(s => s == benchmarkName)), Times.Once);
        }

        // ScenarioId: SCN-e5a35aca
        [Fact]
        public void FinishBenchmark_WithName_ForwardsToAllOutputs()
        {
            var benchmarkName = "MyBenchmark";
            _output1.Setup(o => o.FinishBenchmark(benchmarkName));
            _output2.Setup(o => o.FinishBenchmark(benchmarkName));

            _sut.FinishBenchmark(benchmarkName);

            _output1.Verify(o => o.FinishBenchmark(It.Is<string>(s => s == benchmarkName)), Times.Once);
            _output2.Verify(o => o.FinishBenchmark(It.Is<string>(s => s == benchmarkName)), Times.Once);
        }

        // ScenarioId: SCN-5916e6bb
        [Fact]
        public void WriteRun_WithReport_ForwardsToAllOutputs()
        {
            var report = new BenchmarkRunReport(TimeSpan.FromSeconds(1), new List<MetricRunReport>(), new List<Exception>());
            _output1.Setup(o => o.WriteRun(report, false));
            _output2.Setup(o => o.WriteRun(report, false));

            _sut.WriteRun(report, false);

            _output1.Verify(o => o.WriteRun(It.Is<BenchmarkRunReport>(r => r.Elapsed == report.Elapsed), It.Is<bool>(b => b == false)), Times.Once);
            _output2.Verify(o => o.WriteRun(It.Is<BenchmarkRunReport>(r => r.Elapsed == report.Elapsed), It.Is<bool>(b => b == false)), Times.Once);
        }

        // ScenarioId: SCN-cd73fccc
        [Fact]
        public void WriteBenchmark_WithResults_ForwardsToAllOutputs()
        {
            var settings = CreateSettings();
            var runs = new List<BenchmarkRunReport>();
            var data = new BenchmarkResults("TestBench", settings, runs);
            var results = new BenchmarkFinalResults(data, new List<AssertionResult>());

            BenchmarkFinalResults capturedArg1 = null;
            BenchmarkFinalResults capturedArg2 = null;
            _output1.Setup(o => o.WriteBenchmark(It.IsAny<BenchmarkFinalResults>()))
                    .Callback<BenchmarkFinalResults>(r => capturedArg1 = r);
            _output2.Setup(o => o.WriteBenchmark(It.IsAny<BenchmarkFinalResults>()))
                    .Callback<BenchmarkFinalResults>(r => capturedArg2 = r);

            _sut.WriteBenchmark(results);

            Assert.NotNull(capturedArg1);
            Assert.Equal("TestBench", capturedArg1.BenchmarkName);
            Assert.NotNull(capturedArg2);
            Assert.Equal("TestBench", capturedArg2.BenchmarkName);
        }

        // ScenarioId: SCN-429346f3
        [Fact]
        public void Error_BothOverloads_ForwardCorrectly()
        {
            var message = "error msg";
            _output1.Setup(o => o.Error(message));
            _output2.Setup(o => o.Error(message));

            _sut.Error(message);

            _output1.Verify(o => o.Error(It.Is<string>(s => s == message)), Times.Once);
            _output2.Verify(o => o.Error(It.Is<string>(s => s == message)), Times.Once);
        }

        [Fact]
        public void Constructor_WithEmptyList_DoesNotThrow()
        {
            var sut = new CompositeBenchmarkOutput();
            // Should not throw — an empty output list is valid
            sut.WriteLine("test");
            Assert.IsType<CompositeBenchmarkOutput>(sut);
        }

        [Fact]
        public void WriteRun_IsWarmupTrue_ForwardsWarmupFlagToAllOutputs()
        {
            var report = new BenchmarkRunReport(TimeSpan.FromSeconds(2), new List<MetricRunReport>(), new List<Exception>());
            _output1.Setup(o => o.WriteRun(report, true));
            _output2.Setup(o => o.WriteRun(report, true));

            _sut.WriteRun(report, true);

            _output1.Verify(o => o.WriteRun(It.IsAny<BenchmarkRunReport>(), It.Is<bool>(b => b == true)), Times.Once);
            _output2.Verify(o => o.WriteRun(It.IsAny<BenchmarkRunReport>(), It.Is<bool>(b => b == true)), Times.Once);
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
