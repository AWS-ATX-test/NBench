// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Threading;
using NBench.Tracing;
using Xunit;

namespace NBench.Tests
{
    public class TraceEventTests
    {
        // ---- TraceMessage (tested via Info subclass, which is simple and has no extra state) ----

        // ScenarioId: SCN-bb77eb1f
        [Fact]
        public void TraceMessage_ToString_HappyPath_ContainsAllExpectedParts()
        {
            var msg = new Info("test info message");

            var result = msg.ToString();

            // Must contain the trace indicator
            Assert.Contains(TraceMessage.TraceIndicator, result);
            // Must contain the level in uppercase
            Assert.Contains("INFO", result);
            // Must contain the message text
            Assert.Contains("test info message", result);
        }

        [Fact]
        public void TraceMessage_ToString_ContainsLevelUppercased_ForWarningAndDebug()
        {
            var warningMsg = new NBench.Tracing.Warning("a warning");
            var debugMsg = new NBench.Tracing.Debug("a debug");

            var warningResult = warningMsg.ToString();
            var debugResult = debugMsg.ToString();

            Assert.Contains("WARNING", warningResult);
            Assert.Contains("DEBUG", debugResult);
            // Both contain the trace indicator
            Assert.Contains(TraceMessage.TraceIndicator, warningResult);
            Assert.Contains(TraceMessage.TraceIndicator, debugResult);
        }

        [Fact]
        public void TraceMessage_Properties_AreCorrectlySet()
        {
            var before = DateTime.UtcNow;
            var msg = new Info("property test");
            var after = DateTime.UtcNow;

            Assert.Equal("property test", msg.Message);
            Assert.Equal(TraceLevel.Info, msg.Level);
            Assert.True(msg.Timestamp >= before && msg.Timestamp <= after);
            Assert.Equal(Thread.CurrentThread.ManagedThreadId, msg.ThreadId);
        }

        // ---- NBench.Tracing.Error ----

        // ScenarioId: SCN-dbe52c03
        [Fact]
        public void Error_ToString_HappyPath_ContainsBaseAndCauseSection()
        {
            var error = new NBench.Tracing.Error("some error happened");

            var result = error.ToString();

            Assert.Contains(TraceMessage.TraceIndicator, result);
            Assert.Contains("ERROR", result);
            Assert.Contains("some error happened", result);
            // Cause is null so should show "Unknown"
            Assert.Contains("Unknown", result);
        }

        // ScenarioId: SCN-65c81a24
        [Fact]
        public void Error_ToString_CauseIsNotNull_CauseToStringIncluded()
        {
            var cause = new InvalidOperationException("root cause message");
            var error = new NBench.Tracing.Error(cause, "wrapping error");

            var result = error.ToString();

            Assert.Contains("ERROR", result);
            Assert.Contains("wrapping error", result);
            // The Cause.ToString() should appear in the output
            Assert.True(result.Contains("root cause message") || result.Contains("InvalidOperationException"),
                $"Expected result to contain root cause info but got: {result}");
            // Should NOT say "Unknown" when cause is provided
            Assert.DoesNotContain("Unknown", result);
        }

        // ScenarioId: SCN-e083abc9
        [Fact]
        public void Error_ToString_CauseIsNull_ShowsUnknown()
        {
            // Use string-only constructor — Cause property will be null
            var error = new NBench.Tracing.Error("error with no cause");

            var result = error.ToString();

            Assert.Contains("ERROR", result);
            Assert.Contains("error with no cause", result);
            // When Cause is null, "Unknown" is substituted
            Assert.Contains("Unknown", result);
            // The null-safe operator means no exception type name appears
            Assert.DoesNotContain("InvalidOperationException", result);
        }

        [Fact]
        public void Error_Cause_IsNullWhenNotProvided()
        {
            var error = new NBench.Tracing.Error("msg only");

            Assert.Null(error.Cause);
            Assert.Equal("msg only", error.Message);
            Assert.Equal(TraceLevel.Error, error.Level);
        }

        [Fact]
        public void Error_Cause_IsSetWhenProvided()
        {
            var cause = new ArgumentException("arg error");
            var error = new NBench.Tracing.Error(cause, "wrapper");

            Assert.NotNull(error.Cause);
            Assert.Same(cause, error.Cause);
            Assert.Equal("wrapper", error.Message);
        }

        [Fact]
        public void TraceMessage_TraceIndicator_IsExpectedValue()
        {
            Assert.Equal("[NBench]", TraceMessage.TraceIndicator);
            Assert.NotEmpty(TraceMessage.TraceIndicator);
        }

        [Fact]
        public void Error_ToString_IncludesNewlineBeforeCause()
        {
            var cause = new Exception("cause");
            var error = new NBench.Tracing.Error(cause, "message");

            var result = error.ToString();

            // The base.ToString() + Environment.NewLine + Cause section
            Assert.Contains(Environment.NewLine, result);
            Assert.Contains("Cause:", result);
        }

        [Fact]
        public void TraceMessage_ToString_IncludesThreadIdPaddedWithThread()
        {
            var msg = new Info("thread test");
            var result = msg.ToString();

            // Thread part should be formatted with "Thread " prefix
            Assert.Contains("Thread ", result);
            Assert.Contains(TraceMessage.TraceIndicator, result);
        }

        [Fact]
        public void Error_ToString_WithNullCause_CauseNullConditionUsesUnknownFallback()
        {
            // Exercises the false branch of Cause?.ToString() - when Cause is null
            // the null-conditional returns null and "Unknown" fallback is used
            var error = new NBench.Tracing.Error("null cause test");

            var result = error.ToString();

            // False branch: Cause?.ToString() is null, so ?? "Unknown" is used
            Assert.Contains("Unknown", result);
            // No exception type names appear since Cause is null
            Assert.NotEmpty(result);
        }

        [Fact]
        public void Info_ToString_ContainsInfoLevel()
        {
            var info = new Info("info level test");
            var result = info.ToString();

            Assert.Contains("[INFO]", result);
            Assert.Contains("info level test", result);
            Assert.Contains(TraceMessage.TraceIndicator, result);
        }
    }
}
