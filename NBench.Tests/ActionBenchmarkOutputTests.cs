// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using NBench;
using NBench.Collection;
using NBench.Metrics;
using NBench.Reporting;
using NBench.Reporting.Targets;
using NBench.Sdk;
using Xunit;

namespace NBench.Tests
{
    public class ActionBenchmarkOutputTests
    {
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

        private static BenchmarkFinalResults CreateResults(string name = "TestBench")
        {
            var settings = CreateSettings();
            var runs = new List<BenchmarkRunReport>();
            var data = new BenchmarkResults(name, settings, runs);
            return new BenchmarkFinalResults(data, new List<AssertionResult>());
        }

        // ScenarioId: SCN-c309006f
        [Fact]
        public void WriteLine_WithWriteAction_InvokesAction()
        {
            string captured = null;
            var sut = new ActionBenchmarkOutput(
                runAction: (r, b) => { },
                benchmarkAction: results => { },
                writeLineAction: msg => { captured = msg; });

            sut.WriteLine("hello world");

            Assert.NotNull(captured);
            Assert.Equal("hello world", captured);
        }

        // ScenarioId: SCN-1bfe1c8e
        [Fact]
        public void Warning_WithMessage_DoesNotInvokeAnyAction()
        {
            var callCount = 0;
            var sut = new ActionBenchmarkOutput(
                runAction: (r, b) => { callCount++; },
                benchmarkAction: results => { callCount++; },
                writeLineAction: msg => { callCount++; });

            sut.Warning("a warning");

            // Warning is a no-op, so callCount should still be 0
            Assert.Equal(0, callCount);
            Assert.IsType<ActionBenchmarkOutput>(sut);
        }

        // ScenarioId: SCN-27ed77ab
        [Fact]
        public void Error_ExceptionString_DoesNotInvokeAnyAction()
        {
            var callCount = 0;
            var sut = new ActionBenchmarkOutput(
                runAction: (r, b) => { callCount++; },
                benchmarkAction: results => { callCount++; },
                writeLineAction: msg => { callCount++; });

            sut.Error(new InvalidOperationException("test"), "error msg");

            Assert.Equal(0, callCount);
            Assert.IsType<ActionBenchmarkOutput>(sut);
        }

        // ScenarioId: SCN-12cf3ac4
        [Fact]
        public void Error_String_DoesNotInvokeAnyAction()
        {
            var callCount = 0;
            var sut = new ActionBenchmarkOutput(
                runAction: (r, b) => { callCount++; },
                benchmarkAction: results => { callCount++; },
                writeLineAction: msg => { callCount++; });

            sut.Error("error only");

            Assert.Equal(0, callCount);
            Assert.IsType<ActionBenchmarkOutput>(sut);
        }

        // ScenarioId: SCN-b3ca4e87
        [Fact]
        public void StartBenchmark_WithName_DoesNotInvokeAnyAction()
        {
            var callCount = 0;
            var sut = new ActionBenchmarkOutput(
                runAction: (r, b) => { callCount++; },
                benchmarkAction: results => { callCount++; },
                writeLineAction: msg => { callCount++; });

            sut.StartBenchmark("MyBenchmark");

            Assert.Equal(0, callCount);
            Assert.IsType<ActionBenchmarkOutput>(sut);
        }

        // ScenarioId: SCN-6fe9c8b8
        [Fact]
        public void SkipBenchmark_WithName_DoesNotInvokeAnyAction()
        {
            var callCount = 0;
            var sut = new ActionBenchmarkOutput(
                runAction: (r, b) => { callCount++; },
                benchmarkAction: results => { callCount++; },
                writeLineAction: msg => { callCount++; });

            sut.SkipBenchmark("MyBenchmark");

            Assert.Equal(0, callCount);
            Assert.IsType<ActionBenchmarkOutput>(sut);
        }

        // ScenarioId: SCN-e273ec6f
        [Fact]
        public void FinishBenchmark_WithName_DoesNotInvokeAnyAction()
        {
            var callCount = 0;
            var sut = new ActionBenchmarkOutput(
                runAction: (r, b) => { callCount++; },
                benchmarkAction: results => { callCount++; },
                writeLineAction: msg => { callCount++; });

            sut.FinishBenchmark("MyBenchmark");

            Assert.Equal(0, callCount);
            Assert.IsType<ActionBenchmarkOutput>(sut);
        }

        // ScenarioId: SCN-9646de83
        [Fact]
        public void WriteRun_WithRunAction_InvokesAction()
        {
            BenchmarkRunReport capturedReport = default;
            bool capturedIsWarmup = false;

            var sut = new ActionBenchmarkOutput(
                runAction: (r, b) => { capturedReport = r; capturedIsWarmup = b; },
                benchmarkAction: results => { },
                writeLineAction: msg => { });

            var report = new BenchmarkRunReport(TimeSpan.FromMilliseconds(100), new List<MetricRunReport>(), new List<Exception>());
            sut.WriteRun(report, true);

            Assert.Equal(TimeSpan.FromMilliseconds(100), capturedReport.Elapsed);
            Assert.True(capturedIsWarmup);
        }

        // ScenarioId: SCN-3454acb3
        [Fact]
        public void WriteBenchmark_WithBenchmarkAction_InvokesAction()
        {
            BenchmarkFinalResults capturedResults = null;

            var sut = new ActionBenchmarkOutput(
                runAction: (r, b) => { },
                benchmarkAction: results => { capturedResults = results; },
                writeLineAction: msg => { });

            var finalResults = CreateResults("BenchmarkA");
            sut.WriteBenchmark(finalResults);

            Assert.NotNull(capturedResults);
            Assert.Equal("BenchmarkA", capturedResults.BenchmarkName);
        }

        // ScenarioId: SCN-af3fe641
        [Fact]
        public void Error_AllNoOpMethods_DoNotInvokeAnyAction()
        {
            var actionCallCount = 0;
            var sut = new ActionBenchmarkOutput(
                runAction: (r, b) => { actionCallCount++; },
                benchmarkAction: results => { actionCallCount++; },
                writeLineAction: msg => { actionCallCount++; });

            sut.Error("test error string");
            sut.Error(new Exception("ex"), "test error with exception");
            sut.Warning("warn");
            sut.StartBenchmark("b");
            sut.SkipBenchmark("b");
            sut.FinishBenchmark("b");

            Assert.Equal(0, actionCallCount);
            Assert.IsType<ActionBenchmarkOutput>(sut);
        }

        [Fact]
        public void Constructor_WithNullActions_UsesDefaults()
        {
            var sut = new ActionBenchmarkOutput(runAction: null, benchmarkAction: null, writeLineAction: null);
            // Should not throw with null actions — defaults are used
            var report = new BenchmarkRunReport(TimeSpan.FromMilliseconds(100), new List<MetricRunReport>(), new List<Exception>());
            sut.WriteRun(report, false);
            sut.WriteLine("hello");
            sut.WriteBenchmark(CreateResults());

            Assert.IsType<ActionBenchmarkOutput>(sut);
        }

        [Fact]
        public void WriteRun_IsWarmupFalse_ActionReceivesFalseFlag()
        {
            bool capturedIsWarmup = true; // start true, expect it becomes false

            var sut = new ActionBenchmarkOutput(
                runAction: (r, b) => { capturedIsWarmup = b; },
                benchmarkAction: results => { },
                writeLineAction: msg => { });

            var report = new BenchmarkRunReport(TimeSpan.FromMilliseconds(50), new List<MetricRunReport>(), new List<Exception>());
            sut.WriteRun(report, false);

            Assert.False(capturedIsWarmup);
            Assert.Equal(TimeSpan.FromMilliseconds(50), report.Elapsed);
        }

        [Fact]
        public void Constructor_TwoActionOverload_WrapsRunActionCorrectly()
        {
            BenchmarkRunReport capturedReport = default;
            BenchmarkFinalResults capturedFinal = null;

            var sut = new ActionBenchmarkOutput(
                runAction: (r) => { capturedReport = r; },
                benchmarkAction: results => { capturedFinal = results; });

            var report = new BenchmarkRunReport(TimeSpan.FromMilliseconds(200), new List<MetricRunReport>(), new List<Exception>());
            var finalResults = CreateResults("TwoActionBench");
            sut.WriteRun(report, false);
            sut.WriteBenchmark(finalResults);

            Assert.Equal(TimeSpan.FromMilliseconds(200), capturedReport.Elapsed);
            Assert.NotNull(capturedFinal);
            Assert.Equal("TwoActionBench", capturedFinal.BenchmarkName);
        }
    }
}
