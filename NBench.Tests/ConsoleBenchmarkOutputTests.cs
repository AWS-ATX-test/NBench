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
using Xunit;

namespace NBench.Tests
{
    public class ConsoleBenchmarkOutputTests
    {
        private readonly ConsoleBenchmarkOutput _sut = new ConsoleBenchmarkOutput();

        private static BenchmarkSettings CreateSettings(string description = "")
        {
            return new BenchmarkSettings(
                TestMode.Measurement,
                RunMode.Iterations,
                10,
                1000,
                new List<IBenchmarkSetting>(),
                new Dictionary<MetricName, MetricsCollectorSelector>(),
                description,
                string.Empty,
                new Mock<IBenchmarkTrace>().Object);
        }

        private static BenchmarkRunReport CreateRunReport()
        {
            return new BenchmarkRunReport(TimeSpan.FromMilliseconds(100), new List<MetricRunReport>(), new List<Exception>());
        }

        private static BenchmarkFinalResults CreateResults(
            string name = "TestBench",
            string description = "",
            List<AssertionResult> assertions = null,
            List<Exception> runExceptions = null)
        {
            var settings = CreateSettings(description);
            settings.SkipWarmups = false;

            var runExc = runExceptions ?? new List<Exception>();
            var runs = new List<BenchmarkRunReport>
            {
                new BenchmarkRunReport(TimeSpan.FromMilliseconds(100), new List<MetricRunReport>(), runExc)
            };
            var data = new BenchmarkResults(name, settings, runs);
            return new BenchmarkFinalResults(data, assertions ?? new List<AssertionResult>());
        }

        [Fact]
        public void WriteRun_IsWarmupTrue_PrintsBeginWarmupBanner()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.WriteRun(CreateRunReport(), isWarmup: true);

                var output = writer.ToString();
                Assert.Contains("--------------- BEGIN WARMUP ---------------", output);
                Assert.DoesNotContain("--------------- BEGIN RUN ---------------", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        [Fact]
        public void WriteRun_IsWarmupFalse_PrintsBeginRunBanner()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.WriteRun(CreateRunReport(), isWarmup: false);

                var output = writer.ToString();
                Assert.Contains("--------------- BEGIN RUN ---------------", output);
                Assert.DoesNotContain("--------------- BEGIN WARMUP ---------------", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        [Fact]
        public void WriteRun_IsWarmupTrue_PrintsEndWarmupBanner()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.WriteRun(CreateRunReport(), isWarmup: true);

                var output = writer.ToString();
                Assert.Contains("--------------- END WARMUP ---------------", output);
                Assert.DoesNotContain("--------------- END RUN ---------------", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        [Fact]
        public void WriteRun_IsWarmupFalse_PrintsEndRunBanner()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.WriteRun(CreateRunReport(), isWarmup: false);

                var output = writer.ToString();
                Assert.Contains("--------------- END RUN ---------------", output);
                Assert.DoesNotContain("--------------- END WARMUP ---------------", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        [Fact]
        public void WriteBenchmark_WithAssertionResults_EmitsAssertionsSection()
        {
            var assertions = new List<AssertionResult>
            {
                new AssertionResult(new Mock<MetricName>().Object, "Assert OK", true)
            };
            var results = CreateResults(assertions: assertions);

            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.WriteBenchmark(results);

                var output = writer.ToString();
                Assert.Contains("--------------- ASSERTIONS ---------------", output);
                Assert.Contains("Assert OK", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        [Fact]
        public void WriteBenchmark_WithNoAssertionResults_OmitsAssertionsSection()
        {
            var results = CreateResults(assertions: new List<AssertionResult>());

            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.WriteBenchmark(results);

                var output = writer.ToString();
                Assert.DoesNotContain("--------------- ASSERTIONS ---------------", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        [Fact]
        public void WriteBenchmark_PassedAssertion_UsesDarkGreenColor()
        {
            var assertions = new List<AssertionResult>
            {
                new AssertionResult(new Mock<MetricName>().Object, "Passed assertion", true)
            };
            var results = CreateResults(assertions: assertions);

            var innerWriter = new StringWriter();
            var capturingWriter = new ColorCapturingWriter(innerWriter, () => Console.ForegroundColor);
            Console.SetOut(capturingWriter);
            try
            {
                _sut.WriteBenchmark(results);

                var output = innerWriter.ToString();
                Assert.Contains("Passed assertion", output);
                Assert.Equal(ConsoleColor.DarkGreen, capturingWriter.LastForegroundColorBeforeAssertionWrite);
            }
            finally
            {
                Console.ResetColor();
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        [Fact]
        public void WriteBenchmark_FailedAssertion_UsesDarkRedColor()
        {
            var assertions = new List<AssertionResult>
            {
                new AssertionResult(new Mock<MetricName>().Object, "Failed assertion", false)
            };
            var results = CreateResults(assertions: assertions);

            var innerWriter = new StringWriter();
            var capturingWriter = new ColorCapturingWriter(innerWriter, () => Console.ForegroundColor);
            Console.SetOut(capturingWriter);
            try
            {
                _sut.WriteBenchmark(results);

                var output = innerWriter.ToString();
                Assert.Contains("Failed assertion", output);
                Assert.Equal(ConsoleColor.DarkRed, capturingWriter.LastForegroundColorBeforeAssertionWrite);
            }
            finally
            {
                Console.ResetColor();
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        [Fact]
        public void WriteBenchmark_FaultedData_EmitsExceptionsSection()
        {
            var exceptions = new List<Exception> { new InvalidOperationException("boom") };
            var results = CreateResults(runExceptions: exceptions);

            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.WriteBenchmark(results);

                var output = writer.ToString();
                Assert.Contains("--------------- EXCEPTIONS ---------------", output);
                Assert.True(output.Contains("boom") || output.Contains("InvalidOperationException"));
            }
            finally
            {
                Console.ResetColor();
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        [Fact]
        public void WriteBenchmark_NonFaultedData_OmitsExceptionsSection()
        {
            var results = CreateResults();

            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.WriteBenchmark(results);

                var output = writer.ToString();
                Assert.DoesNotContain("--------------- EXCEPTIONS ---------------", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        // ScenarioId: SCN-a8a2ec40
        [Fact]
        public void WriteRun_HappyPath_WritesElapsedTime()
        {
            var report = new BenchmarkRunReport(TimeSpan.FromMilliseconds(250), new List<MetricRunReport>(), new List<Exception>());
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.WriteRun(report, false);

                var output = writer.ToString();
                Assert.Contains("Elapsed:", output);
                Assert.Contains("BEGIN RUN", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        // ScenarioId: SCN-ad800952
        [Fact]
        public void WriteBenchmark_HappyPath_WritesResultsHeader()
        {
            var results = CreateResults("HappyBench");
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.WriteBenchmark(results);

                var output = writer.ToString();
                Assert.Contains("HappyBench", output);
                Assert.Contains("DATA", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        // ScenarioId: SCN-e5e9e158
        [Fact]
        public void WriteLine_HappyPath_WritesToConsole()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.WriteLine("hello from test");

                var output = writer.ToString();
                Assert.Contains("hello from test", output);
                Assert.True(output.Length > 0);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        // ScenarioId: SCN-b885fe15
        [Fact]
        public void Warning_HappyPath_WritesWarningPrefix()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.Warning("something went wrong");

                var output = writer.ToString();
                Assert.Contains("WARNING:", output);
                Assert.Contains("something went wrong", output);
            }
            finally
            {
                Console.ResetColor();
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        // ScenarioId: SCN-190d0cb8
        [Fact]
        public void Error_ExceptionString_HappyPath_WritesErrorAndException()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                var ex = new InvalidOperationException("test exception");
                _sut.Error(ex, "error context");

                var output = writer.ToString();
                Assert.Contains("ERROR:", output);
                Assert.Contains("error context", output);
            }
            finally
            {
                Console.ResetColor();
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        // ScenarioId: SCN-d189513b
        [Fact]
        public void Error_String_HappyPath_WritesErrorPrefix()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.Error("error only message");

                var output = writer.ToString();
                Assert.Contains("ERROR:", output);
                Assert.Contains("error only message", output);
            }
            finally
            {
                Console.ResetColor();
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        // ScenarioId: SCN-830c9401
        [Fact]
        public void StartBenchmark_HappyPath_WritesStartingMessage()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.StartBenchmark("BenchA");

                var output = writer.ToString();
                Assert.Contains("STARTING", output);
                Assert.Contains("BenchA", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        // ScenarioId: SCN-3a736fe0
        [Fact]
        public void SkipBenchmark_HappyPath_WritesNotrunMessage()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.SkipBenchmark("BenchB");

                var output = writer.ToString();
                Assert.Contains("NOTRUN", output);
                Assert.Contains("BenchB", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        // ScenarioId: SCN-b58960a8
        [Fact]
        public void FinishBenchmark_HappyPath_WritesFinishedMessage()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.FinishBenchmark("BenchC");

                var output = writer.ToString();
                Assert.Contains("FINISHED", output);
                Assert.Contains("BenchC", output);
            }
            finally
            {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        // ScenarioId: SCN-4c6fab98
        [Fact]
        public void Error_HappyPath_BothOverloads_WriteToConsole()
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            try
            {
                _sut.Error("plain error");
                _sut.Error(new Exception("ex msg"), "error with exception");

                var output = writer.ToString();
                Assert.Contains("plain error", output);
                Assert.Contains("error with exception", output);
            }
            finally
            {
                Console.ResetColor();
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
            }
        }

        /// <summary>
        /// Helper TextWriter that captures the Console.ForegroundColor at the time the assertion message is written.
        /// Tracks the color when a line follows the ASSERTIONS header.
        /// </summary>
        private class ColorCapturingWriter : TextWriter
        {
            private readonly TextWriter _inner;
            private readonly Func<ConsoleColor> _colorGetter;
            public ConsoleColor? LastForegroundColorBeforeAssertionWrite { get; private set; }

            // Track whether we're currently inside the assertions block (after ASSERTIONS header)
            private bool _inAssertionsBlock = false;

            public ColorCapturingWriter(TextWriter inner, Func<ConsoleColor> colorGetter)
            {
                _inner = inner;
                _colorGetter = colorGetter;
            }

            public override System.Text.Encoding Encoding => _inner.Encoding;

            public override void WriteLine(string value)
            {
                if (value != null && value.Contains("ASSERTIONS"))
                {
                    _inAssertionsBlock = true;
                }
                else if (_inAssertionsBlock && value != null
                    && !string.IsNullOrWhiteSpace(value)
                    && !value.Contains("RESULTS")
                    && !value.Contains("DATA"))
                {
                    // This is an assertion message line — capture the current color
                    LastForegroundColorBeforeAssertionWrite = _colorGetter();
                }

                _inner.WriteLine(value);
            }

            public override void Write(string value)
            {
                _inner.Write(value);
            }
        }
    }
}
