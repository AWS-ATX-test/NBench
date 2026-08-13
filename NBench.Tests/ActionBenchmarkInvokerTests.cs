// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using Xunit;
using NBench.Sdk;

namespace NBench.Tests
{
    public class ActionBenchmarkInvokerTests
    {
        private static BenchmarkContext CreateContext()
        {
            return BenchmarkContext.Empty;
        }

        [Fact]
        public void InvokePerfSetup_WithPositiveRunCount_ExecutesRunActionExactly_RunCount_Times()
        {
            var counter = 0;
            var sut = new ActionBenchmarkInvoker(
                "TestBenchmark",
                ActionBenchmarkInvoker.NoOp,
                ctx => counter++,
                ActionBenchmarkInvoker.NoOp
            );
            var ctx = CreateContext();

            sut.InvokePerfSetup(5L, ctx);
            sut.InvokeRun(ctx);

            Assert.Equal(5, counter);
        }

        [Fact]
        public void InvokePerfSetup_WithRunCountZero_NeverExecutesRunAction()
        {
            var counter = 0;
            var setupCounter = 0;
            var sut = new ActionBenchmarkInvoker(
                "TestBenchmark",
                ctx => setupCounter++,
                ctx => counter++,
                ActionBenchmarkInvoker.NoOp
            );
            var ctx = CreateContext();

            sut.InvokePerfSetup(0L, ctx);
            sut.InvokeRun(ctx);

            Assert.Equal(0, counter);
            Assert.Equal(1, setupCounter);
        }

        [Fact]
        public void InvokePerfSetup_WithRunCountOne_ExecutesRunActionExactlyOnce()
        {
            var counter = 0;
            var sut = new ActionBenchmarkInvoker(
                "TestBenchmark",
                ActionBenchmarkInvoker.NoOp,
                ctx => counter++,
                ActionBenchmarkInvoker.NoOp
            );
            var ctx = CreateContext();

            sut.InvokePerfSetup(1L, ctx);
            sut.InvokeRun(ctx);

            Assert.Equal(1, counter);
        }

        [Fact]
        public void InvokePerfSetup_DelegatesToSingleArgOverload_ForSetupAction()
        {
            var setupCounter = 0;
            var sut = new ActionBenchmarkInvoker(
                "TestBenchmark",
                ctx => setupCounter++,
                ActionBenchmarkInvoker.NoOp,
                ActionBenchmarkInvoker.NoOp
            );
            var ctx = CreateContext();

            sut.InvokePerfSetup(3L, ctx);
            // Do NOT call InvokeRun

            Assert.Equal(1, setupCounter);
        }

        [Fact]
        public void InvokePerfSetup_ActualRunAction_Replaced_SoSubsequentInvokeRunUsesLoopedAction()
        {
            var items = new List<int>();
            var sut = new ActionBenchmarkInvoker(
                "TestBenchmark",
                ActionBenchmarkInvoker.NoOp,
                ctx => items.Add(1),
                ActionBenchmarkInvoker.NoOp
            );
            var ctx = CreateContext();

            sut.InvokePerfSetup(4L, ctx);
            sut.InvokeRun(ctx);

            Assert.Equal(4, items.Count);
        }

        // ScenarioId: SCN-baa90360
        [Fact]
        public void InvokePerfSetup_HappyPath()
        {
            var setupCalled = false;
            var sut = new ActionBenchmarkInvoker(
                "TestBenchmark",
                ctx => setupCalled = true,
                ActionBenchmarkInvoker.NoOp,
                ActionBenchmarkInvoker.NoOp
            );
            var ctx = CreateContext();

            sut.InvokePerfSetup(ctx);

            Assert.True(setupCalled);
        }

        // ScenarioId: SCN-761e1c9d
        [Fact]
        public void InvokeRun_HappyPath()
        {
            var runCalled = false;
            var sut = new ActionBenchmarkInvoker(
                "TestBenchmark",
                ActionBenchmarkInvoker.NoOp,
                ctx => runCalled = true,
                ActionBenchmarkInvoker.NoOp
            );
            var ctx = CreateContext();

            sut.InvokeRun(ctx);

            Assert.True(runCalled);
        }

        // ScenarioId: SCN-20978f84
        [Fact]
        public void InvokePerfCleanup_HappyPath()
        {
            var cleanupCalled = false;
            var sut = new ActionBenchmarkInvoker(
                "TestBenchmark",
                ActionBenchmarkInvoker.NoOp,
                ActionBenchmarkInvoker.NoOp,
                ctx => cleanupCalled = true
            );
            var ctx = CreateContext();

            sut.InvokePerfCleanup(ctx);

            Assert.True(cleanupCalled);
        }

        [Fact]
        public void BenchmarkName_IsSetCorrectly()
        {
            var sut = new ActionBenchmarkInvoker("MyBenchmark", ActionBenchmarkInvoker.NoOp);
            Assert.Equal("MyBenchmark", sut.BenchmarkName);
        }

        [Fact]
        public void NoOp_DoesNotThrow()
        {
            var ctx = CreateContext();
            // Should not throw
            ActionBenchmarkInvoker.NoOp(ctx);
            Assert.NotNull(ActionBenchmarkInvoker.NoOp);
        }

        [Fact]
        public void TwoArgConstructor_WorksCorrectly()
        {
            var runCalled = false;
            var sut = new ActionBenchmarkInvoker("TestBench", ctx => runCalled = true);
            var ctx = CreateContext();

            sut.InvokeRun(ctx);

            Assert.True(runCalled);
            Assert.Equal("TestBench", sut.BenchmarkName);
        }
    }
}
