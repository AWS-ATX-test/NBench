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
using NBench.Sdk;
using Xunit;

namespace NBench.Tests
{
    public class TeamCityBenchmarkOutputTests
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

        private static BenchmarkFinalResults CreateResults(
            string name = "MyBenchmark",
            List<AssertionResult> assertions = null,
            List<Exception> runExceptions = null)
        {
            var settings = CreateSettings();
            var runExc = runExceptions ?? new List<Exception>();
            var runs = new List<BenchmarkRunReport>
            {
                new BenchmarkRunReport(TimeSpan.FromMilliseconds(100), new List<MetricRunReport>(), runExc)
            };
            var data = new BenchmarkResults(name, settings, runs);
            return new BenchmarkFinalResults(data, assertions ?? new List<AssertionResult>());
        }

        [Fact]
        public void WriteBenchmark_AssertionResultsCountGreaterThanZero_EmitsAssertionsHeader()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var assertions = new List<AssertionResult>
            {
                new AssertionResult(new Mock<MetricName>().Object, "assertion message", true)
            };
            var results = CreateResults(assertions: assertions);

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.Contains("testStdOut", output);
            Assert.Contains("ASSERTIONS", output);
            Assert.DoesNotContain("testFailed", output);
        }

        [Fact]
        public void WriteBenchmark_AssertionResultsCountIsZero_DoesNotEmitAssertionsHeader()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var results = CreateResults(assertions: new List<AssertionResult>());

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.DoesNotContain("ASSERTIONS", output);
            Assert.DoesNotContain("testStdErr", output);
            Assert.DoesNotContain("testFailed", output);
        }

        [Fact]
        public void WriteBenchmark_AssertionPassed_EmitsAssertionMessageToStdOut()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var assertions = new List<AssertionResult>
            {
                new AssertionResult(new Mock<MetricName>().Object, "assertion passed message", true)
            };
            var results = CreateResults(assertions: assertions);

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.Contains("testStdOut", output);
            Assert.Contains("assertion passed message", output);

            // Verify the assertion message does NOT appear in testStdErr lines
            bool foundInStdErr = false;
            foreach (var line in output.Split('\n'))
            {
                if (line.Contains("testStdErr") && line.Contains("assertion passed message"))
                    foundInStdErr = true;
            }
            Assert.False(foundInStdErr);
            Assert.DoesNotContain("testFailed", output);
        }

        [Fact]
        public void WriteBenchmark_AssertionFailed_EmitsAssertionMessageToStdErr()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var assertions = new List<AssertionResult>
            {
                new AssertionResult(new Mock<MetricName>().Object, "assertion failed message", false)
            };
            var results = CreateResults(assertions: assertions);

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.Contains("testStdErr", output);
            Assert.Contains("assertion failed message", output);
            // Should also emit testFailed since assertion failed
            Assert.Contains("testFailed", output);
        }

        [Fact]
        public void WriteBenchmark_DataIsFaulted_EmitsExceptionsToStdErr()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var exceptions = new List<Exception> { new InvalidOperationException("test error") };
            var results = CreateResults(runExceptions: exceptions);

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.Contains("testStdErr", output);
            Assert.Contains("EXCEPTIONS", output);
            Assert.True(output.Contains("InvalidOperationException") || output.Contains("test error"),
                $"Expected exception info in output but got: {output}");
            Assert.Contains("testFailed", output);
        }

        [Fact]
        public void WriteBenchmark_DataIsNotFaulted_DoesNotEmitExceptions()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var results = CreateResults();

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.DoesNotContain("EXCEPTIONS", output);
            Assert.DoesNotContain("testStdErr", output);
            Assert.DoesNotContain("testFailed", output);
        }

        [Fact]
        public void WriteBenchmark_DataIsFaulted_EmitsTestFailed()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var exceptions = new List<Exception> { new InvalidOperationException("boom") };
            var results = CreateResults("MyBenchmark", runExceptions: exceptions);

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.Contains("testFailed", output);
            Assert.Contains("MyBenchmark", output);
            Assert.Contains("Failed at least one assertion or threw exception.", output);
        }

        [Fact]
        public void WriteBenchmark_AnyAssertionFailed_EmitsTestFailed()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var assertions = new List<AssertionResult>
            {
                new AssertionResult(new Mock<MetricName>().Object, "failed assertion msg", false)
            };
            var results = CreateResults("MyBenchmark", assertions: assertions);

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.Contains("testFailed", output);
            Assert.Contains("MyBenchmark", output);
            Assert.Contains("testStdErr", output);
        }

        [Fact]
        public void WriteBenchmark_NotFaultedAndAllAssertionsPassed_DoesNotEmitTestFailed()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var assertions = new List<AssertionResult>
            {
                new AssertionResult(new Mock<MetricName>().Object, "pass msg", true)
            };
            var results = CreateResults("MyBenchmark", assertions: assertions);

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.DoesNotContain("testFailed", output);
            Assert.Contains("testStdOut", output);
            Assert.Contains("pass msg", output);
            Assert.DoesNotContain("testStdErr", output);
        }

        [Fact]
        public void WriteBenchmark_FaultedWithNoAssertions_Mcdc_FaultedOperandFlipsDecision()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            // IsFaulted = true, assertions = empty (Any returns false)
            var exceptions = new List<Exception> { new Exception("fault") };
            var results = CreateResults("MyBenchmark", assertions: new List<AssertionResult>(), runExceptions: exceptions);

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.Contains("testFailed", output);
            Assert.Contains("EXCEPTIONS", output);
        }

        [Fact]
        public void WriteBenchmark_NotFaultedWithFailedAssertion_Mcdc_AnyAssertionFailedOperandFlipsDecision()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            // IsFaulted = false, assertion failed (Any returns true)
            var assertions = new List<AssertionResult>
            {
                new AssertionResult(new Mock<MetricName>().Object, "failed msg", false)
            };
            var results = CreateResults("MyBenchmark", assertions: assertions);

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.Contains("testFailed", output);
            Assert.DoesNotContain("EXCEPTIONS", output);
            Assert.Contains("testStdErr", output);
            Assert.Contains("failed msg", output);
        }

        [Fact]
        public void WriteBenchmark_UnexpectedWriterFailure_PropagatesException()
        {
            var failingWriter = new FailingTextWriter();
            var sut = new TeamCityBenchmarkOutput(failingWriter);
            var results = CreateResults();

            var ex = Assert.Throws<IOException>(() => sut.WriteBenchmark(results));
            Assert.Equal("write failure", ex.Message);
        }

        // ScenarioId: SCN-7e6c51c7
        [Fact]
        public void WriteBenchmark_HappyPath_WritesDataSection()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var results = CreateResults("HappyBench");

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.Contains("testStdOut", output);
            Assert.Contains("DATA", output);
        }

        // ScenarioId: SCN-628b155c
        [Fact]
        public void WriteLine_HappyPath_IsNoOp()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            sut.WriteLine("any message");

            var output = writer.ToString();
            // WriteLine is no-op for TeamCity output
            Assert.Equal(string.Empty, output);
        }

        // ScenarioId: SCN-9603b990
        [Fact]
        public void Warning_HappyPath_IsNoOp()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            sut.Warning("a warning");

            var output = writer.ToString();
            Assert.Equal(string.Empty, output);
        }

        // ScenarioId: SCN-006b3561
        [Fact]
        public void Error_ExceptionString_HappyPath_IsNoOp()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            sut.Error(new Exception("err"), "error msg");

            var output = writer.ToString();
            Assert.Equal(string.Empty, output);
        }

        // ScenarioId: SCN-214f21ac
        [Fact]
        public void Error_String_HappyPath_IsNoOp()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            sut.Error("plain error");

            var output = writer.ToString();
            Assert.Equal(string.Empty, output);
        }

        // ScenarioId: SCN-2160c89d
        [Fact]
        public void StartBenchmark_HappyPath_WritesTestStartedMessage()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            sut.StartBenchmark("BenchmarkX");

            var output = writer.ToString();
            Assert.Contains("testStarted", output);
            Assert.Contains("BenchmarkX", output);
        }

        // ScenarioId: SCN-7d564e6f
        [Fact]
        public void SkipBenchmark_HappyPath_WritesTestIgnoredMessage()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            sut.SkipBenchmark("SkipBench");

            var output = writer.ToString();
            Assert.Contains("testIgnored", output);
            Assert.Contains("SkipBench", output);
        }

        // ScenarioId: SCN-53095bcb
        [Fact]
        public void FinishBenchmark_HappyPath_WritesTestFinishedMessage()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            sut.FinishBenchmark("FinishBench");

            var output = writer.ToString();
            Assert.Contains("testFinished", output);
            Assert.Contains("FinishBench", output);
        }

        // ScenarioId: SCN-40239bbc
        [Fact]
        public void WriteRun_HappyPath_IsNoOp()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var report = new BenchmarkRunReport(TimeSpan.FromMilliseconds(50), new List<MetricRunReport>(), new List<Exception>());
            sut.WriteRun(report, false);

            var output = writer.ToString();
            Assert.Equal(string.Empty, output);
        }

        // ScenarioId: SCN-86659ff0
        [Fact]
        public void Error_HappyPath_BothOverloads_AreNoOp()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            sut.Error("string only error");
            sut.Error(new Exception("ex"), "with exception");

            var output = writer.ToString();
            Assert.Equal(string.Empty, output);
        }

        [Fact]
        public void StartBenchmark_EscapesSpecialCharacters()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            sut.StartBenchmark("bench[name]");

            var output = writer.ToString();
            Assert.Contains("testStarted", output);
            // Brackets should be escaped to |[ and |]
            Assert.Contains("|[", output);
        }

        [Fact]
        public void WriteBenchmark_TwoFailedAssertions_BothAppearInStdErr()
        {
            var writer = new StringWriter();
            var sut = new TeamCityBenchmarkOutput(writer);
            var assertions = new List<AssertionResult>
            {
                new AssertionResult(new Mock<MetricName>().Object, "first failure", false),
                new AssertionResult(new Mock<MetricName>().Object, "second failure", false)
            };
            var results = CreateResults("MultiFail", assertions: assertions);

            sut.WriteBenchmark(results);

            var output = writer.ToString();
            Assert.Contains("first failure", output);
            Assert.Contains("second failure", output);
            Assert.Contains("testFailed", output);
        }

        /// <summary>
        /// A TextWriter that always throws an IOException when WriteLine is called.
        /// </summary>
        private class FailingTextWriter : TextWriter
        {
            public override System.Text.Encoding Encoding => System.Text.Encoding.UTF8;

            public override void WriteLine(string value)
            {
                throw new IOException("write failure");
            }
        }
    }
}
