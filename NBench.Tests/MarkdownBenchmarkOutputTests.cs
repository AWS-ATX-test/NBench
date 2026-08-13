// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.IO;
using Moq;
using NBench;
using NBench.Collection;
using NBench.Metrics;
using NBench.Reporting;
using NBench.Reporting.Targets;
using NBench.Sdk;
using NBench.Tracing;
using Xunit;

namespace NBench.Tests
{
    public class MarkdownBenchmarkOutputTests : IDisposable
    {
        private readonly string _tempDir;

        public MarkdownBenchmarkOutputTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "MarkdownBenchmarkTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }

        private static BenchmarkSettings CreateSettings(string description = "", bool skipWarmups = false)
        {
            var settings = new BenchmarkSettings(
                TestMode.Measurement,
                RunMode.Iterations,
                10,
                1000,
                new List<IBenchmarkSetting>(),
                new Dictionary<MetricName, MetricsCollectorSelector>(),
                description,
                string.Empty,
                new Mock<IBenchmarkTrace>().Object);
            settings.SkipWarmups = skipWarmups;
            return settings;
        }

        private static BenchmarkFinalResults CreateResults(
            string name = "TestBench",
            string description = "",
            bool skipWarmups = false,
            List<AssertionResult> assertions = null,
            List<Exception> runExceptions = null)
        {
            var settings = CreateSettings(description, skipWarmups);
            var runExc = runExceptions ?? new List<Exception>();
            var runs = new List<BenchmarkRunReport>
            {
                new BenchmarkRunReport(TimeSpan.FromMilliseconds(100), new List<MetricRunReport>(), runExc)
            };
            var data = new BenchmarkResults(name, settings, runs);
            return new BenchmarkFinalResults(data, assertions ?? new List<AssertionResult>());
        }

        private string ReadWrittenFile(string benchmarkName)
        {
            var files = Directory.GetFiles(_tempDir, "*.md", SearchOption.AllDirectories);
            foreach (var f in files)
            {
                if (Path.GetFileName(f).Contains(benchmarkName))
                    return File.ReadAllText(f);
            }
            // fallback: return first file found
            if (files.Length > 0)
                return File.ReadAllText(files[0]);
            return null;
        }

        [Fact]
        public void WriteLine_MessageStartsWithTraceIndicator_AccumulatesInBuilder()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            sut.WriteLine(TraceMessage.TraceIndicator + " some trace data");

            var results = CreateResults("TraceBench1");
            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("TraceBench1");
            Assert.NotNull(content);
            Assert.Contains("## Traces", content);
            Assert.Contains("some trace data", content);
        }

        [Fact]
        public void WriteLine_MessageNotStartingWithTraceIndicator_NotAccumulated()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            sut.WriteLine("some normal log message");

            var results = CreateResults("TraceBench2");
            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("TraceBench2");
            Assert.NotNull(content);
            Assert.DoesNotContain("## Traces", content);
        }

        [Fact]
        public void WriteBenchmark_SkipWarmups_True_EmitsSkipWarmupsLine()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            var results = CreateResults("SkipWarmupsBench", skipWarmups: true);

            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("SkipWarmupsBench");
            Assert.NotNull(content);
            Assert.Contains("SkipWarmups=True", content);
        }

        [Fact]
        public void WriteBenchmark_SkipWarmups_False_OmitsSkipWarmupsLine()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            var results = CreateResults("NoSkipBench", skipWarmups: false);

            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("NoSkipBench");
            Assert.NotNull(content);
            Assert.DoesNotContain("SkipWarmups", content);
        }

        [Fact]
        public void WriteBenchmark_AssertionResultsNotEmpty_EmitsAssertionsSection()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            var assertions = new List<AssertionResult>
            {
                new AssertionResult(new Mock<MetricName>().Object, "ops/s must be >= 100", true)
            };
            var results = CreateResults("AssertionBench", assertions: assertions);

            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("AssertionBench");
            Assert.NotNull(content);
            Assert.Contains("## Benchmark Assertions", content);
            Assert.Contains("* ops/s must be >= 100", content);
        }

        [Fact]
        public void WriteBenchmark_AssertionResultsEmpty_OmitsAssertionsSection()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            var results = CreateResults("NoAssertionBench", assertions: new List<AssertionResult>());

            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("NoAssertionBench");
            Assert.NotNull(content);
            Assert.DoesNotContain("## Benchmark Assertions", content);
        }

        [Fact]
        public void WriteBenchmark_IsFaultedTrue_EmitsExceptionsSection()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            var exceptions = new List<Exception> { new InvalidOperationException("test failure") };
            var results = CreateResults("FaultedBench", runExceptions: exceptions);

            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("FaultedBench");
            Assert.NotNull(content);
            // The exception ToString() goes in the markdown fenced block
            Assert.Contains("```", content);
            Assert.True(content.Contains("test failure") || content.Contains("InvalidOperationException"),
                $"Expected exception info in content but got: {content}");
        }

        [Fact]
        public void WriteBenchmark_IsFaultedFalse_OmitsExceptionsSection()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            var results = CreateResults("NonFaultedBench");

            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("NonFaultedBench");
            Assert.NotNull(content);
            // Note: code blocks for settings use ```ini
            // When not faulted, no exception blocks should appear in the sb (though the MarkdownBenchmarkOutput 
            // code does write "## Exceptions" to Console.Out, the sb itself is only written when IsFaulted=true)
            Assert.DoesNotContain("## Exceptions", content);
        }

        [Fact]
        public void WriteBenchmark_TraceBuilderCreated_EmitsTracesSectionAndResetsBuilder()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            // Call WriteLine with trace message to force lazy StringBuilder creation
            sut.WriteLine(TraceMessage.TraceIndicator + " first run trace data");

            var results1 = CreateResults("TraceResetBench1");
            sut.WriteBenchmark(results1);

            var content1 = ReadWrittenFile("TraceResetBench1");
            Assert.Contains("## Traces", content1);
            Assert.Contains("first run trace data", content1);

            // Write second benchmark without a trace message
            var results2 = CreateResults("TraceResetBench2");
            sut.WriteBenchmark(results2);

            var content2 = ReadWrittenFile("TraceResetBench2");
            // After the builder was cleared, the second file should NOT contain the first trace
            Assert.DoesNotContain("first run trace data", content2);
        }

        [Fact]
        public void WriteBenchmark_TraceBuilderNotCreated_OmitsTracesSection()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            // Do NOT call WriteLine before WriteBenchmark
            var results = CreateResults("NoTraceBench");
            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("NoTraceBench");
            Assert.NotNull(content);
            Assert.DoesNotContain("## Traces", content);
        }

        // ScenarioId: SCN-8a8c7ca7
        [Fact]
        public void WriteLine_HappyPath_TraceMessageStoredForLaterWrite()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            var traceMsg = TraceMessage.TraceIndicator + " happy path trace";
            sut.WriteLine(traceMsg);

            var results = CreateResults("WriteLineHappyBench");
            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("WriteLineHappyBench");
            Assert.NotNull(content);
            Assert.Contains("happy path trace", content);
        }

        // ScenarioId: SCN-635698b6
        [Fact(Skip = "FileNameGenerator and SystemTime are static/internal — cannot be injected or mocked; dependency-failure path not reachable from external tests")]
        public void WriteLine_PropagatesDependencyFailure()
        {
            // Cannot mock FileNameGenerator (static methods, no interface) or SystemTime (internal static class).
            // This scenario cannot be exercised from an external test assembly.
        }

        // ScenarioId: SCN-7564c743
        [Fact]
        public void WriteBenchmark_HappyPath_WritesMarkdownFileWithBenchmarkName()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            var results = CreateResults("HappyBenchmark");

            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("HappyBenchmark");
            Assert.NotNull(content);
            Assert.Contains("# HappyBenchmark", content);
        }

        // ScenarioId: SCN-e3bf0807
        [Fact(Skip = "FileNameGenerator and SystemTime are static/internal — cannot be injected or mocked; dependency-failure path not reachable from external tests")]
        public void WriteBenchmark_PropagatesDependencyFailure()
        {
            // Cannot mock FileNameGenerator (static methods, no interface) or SystemTime (internal static class).
            // This scenario cannot be exercised from an external test assembly.
        }

        // ScenarioId: SCN-b8849c3a
        [Fact]
        public void Warning_HappyPath_IsNoOp()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            // Warning is no-op; no exception should be thrown
            sut.Warning("some warning");

            // No file should be written by Warning
            var files = Directory.GetFiles(_tempDir, "*.md", SearchOption.AllDirectories);
            Assert.Empty(files);
        }

        // ScenarioId: SCN-cefaae71
        [Fact]
        public void Error_ExceptionString_HappyPath_IsNoOp()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            sut.Error(new Exception("test"), "error msg");

            var files = Directory.GetFiles(_tempDir, "*.md", SearchOption.AllDirectories);
            Assert.Empty(files);
        }

        // ScenarioId: SCN-91191674
        [Fact]
        public void Error_String_HappyPath_IsNoOp()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            sut.Error("plain error");

            var files = Directory.GetFiles(_tempDir, "*.md", SearchOption.AllDirectories);
            Assert.Empty(files);
        }

        // ScenarioId: SCN-74698d85
        [Fact]
        public void StartBenchmark_HappyPath_IsNoOp()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            sut.StartBenchmark("MyBenchmark");

            var files = Directory.GetFiles(_tempDir, "*.md", SearchOption.AllDirectories);
            Assert.Empty(files);
        }

        // ScenarioId: SCN-7b230ef7
        [Fact]
        public void SkipBenchmark_HappyPath_IsNoOp()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            sut.SkipBenchmark("MyBenchmark");

            var files = Directory.GetFiles(_tempDir, "*.md", SearchOption.AllDirectories);
            Assert.Empty(files);
        }

        // ScenarioId: SCN-83a328ec
        [Fact]
        public void FinishBenchmark_HappyPath_IsNoOp()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            sut.FinishBenchmark("MyBenchmark");

            var files = Directory.GetFiles(_tempDir, "*.md", SearchOption.AllDirectories);
            Assert.Empty(files);
        }

        // ScenarioId: SCN-afc0fdfc
        [Fact]
        public void WriteRun_HappyPath_IsNoOp()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            var report = new BenchmarkRunReport(TimeSpan.FromMilliseconds(50), new List<MetricRunReport>(), new List<Exception>());
            sut.WriteRun(report, false);

            var files = Directory.GetFiles(_tempDir, "*.md", SearchOption.AllDirectories);
            Assert.Empty(files);
        }

        // ScenarioId: SCN-3a9f268a
        [Fact]
        public void Error_HappyPath_BothOverloads_IsNoOp()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            sut.Error("string only");
            sut.Error(new Exception("ex"), "with exception");

            var files = Directory.GetFiles(_tempDir, "*.md", SearchOption.AllDirectories);
            Assert.Empty(files);
        }

        [Fact]
        public void WriteBenchmark_ContainsBenchmarkNameInFile()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            var results = CreateResults("UniqueBenchmarkName");

            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("UniqueBenchmarkName");
            Assert.NotNull(content);
            Assert.Contains("UniqueBenchmarkName", content);
            Assert.Contains("### System Info", content);
        }

        [Fact]
        public void WriteBenchmark_WithDescription_WritesDescriptionToFile()
        {
            var sut = new MarkdownBenchmarkOutput(_tempDir);
            var results = CreateResults("DescBench", description: "My benchmark description");

            sut.WriteBenchmark(results);

            var content = ReadWrittenFile("DescBench");
            Assert.NotNull(content);
            Assert.Contains("My benchmark description", content);
        }
    }
}
