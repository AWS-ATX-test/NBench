// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Reflection;
using Xunit;
using NBench.Sdk;
using NBench.Sdk.Compiler;

namespace NBench.Tests
{
    // ---- Helper benchmark classes for reflection-based tests ----

    public class SimpleBenchmarkClass
    {
        public static int RunCounter;
        public static int SetupCounter;
        public static int CleanupCounter;

        [PerfSetup]
        public void Setup(BenchmarkContext context)
        {
            SetupCounter++;
        }

        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, RunTimeMilliseconds = 1000, TestMode = TestMode.Measurement)]
        [GcMeasurement(GcMetric.TotalCollections, GcGeneration.Gen0)]
        public void Run(BenchmarkContext context)
        {
            RunCounter++;
        }

        [PerfCleanup]
        public void Cleanup(BenchmarkContext context)
        {
            CleanupCounter++;
        }
    }

    public class DisposableBenchmarkClass : IDisposable
    {
        public static bool DisposeCalled;
        public static int CleanupCounter;

        [PerfSetup]
        public void Setup(BenchmarkContext context) { }

        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, RunTimeMilliseconds = 1000, TestMode = TestMode.Measurement)]
        [GcMeasurement(GcMetric.TotalCollections, GcGeneration.Gen0)]
        public void Run(BenchmarkContext context) { }

        [PerfCleanup]
        public void Cleanup(BenchmarkContext context)
        {
            CleanupCounter++;
        }

        public void Dispose()
        {
            DisposeCalled = true;
        }
    }

    public class ThrowingCleanupBenchmarkClass
    {
        [PerfSetup]
        public void Setup(BenchmarkContext context) { }

        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, RunTimeMilliseconds = 1000, TestMode = TestMode.Measurement)]
        [GcMeasurement(GcMetric.TotalCollections, GcGeneration.Gen0)]
        public void Run(BenchmarkContext context) { }

        [PerfCleanup]
        public void Cleanup(BenchmarkContext context)
        {
            throw new InvalidOperationException("Cleanup failed!");
        }
    }

    // ---- Tests ----

    public class ReflectionBenchmarkInvokerTests
    {
        private static BenchmarkClassMetadata CreateMetadata<T>(
            string runMethodName = "Run",
            string setupMethodName = "Setup",
            string cleanupMethodName = "Cleanup",
            bool skipSetup = false,
            bool skipCleanup = false)
        {
            var type = typeof(T);
            var runMethod = type.GetMethod(runMethodName);
            var setupMethod = skipSetup ? null : type.GetMethod(setupMethodName);
            var cleanupMethod = skipCleanup ? null : type.GetMethod(cleanupMethodName);

            var setup = setupMethod != null
                ? new BenchmarkMethodMetadata(setupMethod, true, false)
                : BenchmarkMethodMetadata.Empty;
            var run = new BenchmarkMethodMetadata(runMethod, true, false);
            var cleanup = cleanupMethod != null
                ? new BenchmarkMethodMetadata(cleanupMethod, true, false)
                : BenchmarkMethodMetadata.Empty;

            return new BenchmarkClassMetadata(type, setup, run, cleanup);
        }

        // ScenarioId: SCN-c474ebfd
        [Fact]
        public void InvokePerfSetup_HappyPath()
        {
            SimpleBenchmarkClass.SetupCounter = 0;

            var metadata = CreateMetadata<SimpleBenchmarkClass>();
            var sut = new ReflectionBenchmarkInvoker(metadata);
            var ctx = BenchmarkContext.Empty;

            sut.InvokePerfSetup(ctx);

            Assert.Equal(1, SimpleBenchmarkClass.SetupCounter);
            Assert.NotNull(sut.BenchmarkName);
        }

        [Fact]
        public void InvokePerfSetup_WithRunCount_LoopsExactNumberOfTimes()
        {
            SimpleBenchmarkClass.RunCounter = 0;

            var metadata = CreateMetadata<SimpleBenchmarkClass>();
            var sut = new ReflectionBenchmarkInvoker(metadata);
            var ctx = BenchmarkContext.Empty;

            sut.InvokePerfSetup(3L, ctx);
            sut.InvokeRun(ctx);

            Assert.Equal(3, SimpleBenchmarkClass.RunCounter);
        }

        [Fact]
        public void InvokePerfSetup_WithRunCountZero_NeverInvokesRunBody()
        {
            SimpleBenchmarkClass.RunCounter = 0;

            var metadata = CreateMetadata<SimpleBenchmarkClass>();
            var sut = new ReflectionBenchmarkInvoker(metadata);
            var ctx = BenchmarkContext.Empty;

            sut.InvokePerfSetup(0L, ctx);
            sut.InvokeRun(ctx);

            Assert.Equal(0, SimpleBenchmarkClass.RunCounter);
        }

        [Fact]
        public void InvokePerfSetup_WithRunCountOne_InvokesRunBodyExactlyOnce()
        {
            SimpleBenchmarkClass.RunCounter = 0;

            var metadata = CreateMetadata<SimpleBenchmarkClass>();
            var sut = new ReflectionBenchmarkInvoker(metadata);
            var ctx = BenchmarkContext.Empty;

            sut.InvokePerfSetup(1L, ctx);
            sut.InvokeRun(ctx);

            Assert.Equal(1, SimpleBenchmarkClass.RunCounter);
        }

        // ScenarioId: SCN-de8fb257
        [Fact]
        public void InvokePerfCleanup_HappyPath()
        {
            SimpleBenchmarkClass.CleanupCounter = 0;

            var metadata = CreateMetadata<SimpleBenchmarkClass>();
            var sut = new ReflectionBenchmarkInvoker(metadata);
            var ctx = BenchmarkContext.Empty;

            sut.InvokePerfSetup(ctx);
            sut.InvokePerfCleanup(ctx);

            Assert.Equal(1, SimpleBenchmarkClass.CleanupCounter);
        }

        [Fact]
        public void InvokePerfCleanup_CallsDispose_WhenInstanceIsIDisposable()
        {
            DisposableBenchmarkClass.DisposeCalled = false;
            DisposableBenchmarkClass.CleanupCounter = 0;

            var metadata = CreateMetadata<DisposableBenchmarkClass>();
            var sut = new ReflectionBenchmarkInvoker(metadata);
            var ctx = BenchmarkContext.Empty;

            sut.InvokePerfSetup(ctx);
            sut.InvokePerfCleanup(ctx);

            Assert.True(DisposableBenchmarkClass.DisposeCalled);
            Assert.Equal(1, DisposableBenchmarkClass.CleanupCounter);
        }

        [Fact]
        public void InvokePerfCleanup_DoesNotCallDispose_WhenInstanceIsNotIDisposable()
        {
            SimpleBenchmarkClass.CleanupCounter = 0;

            var metadata = CreateMetadata<SimpleBenchmarkClass>();
            var sut = new ReflectionBenchmarkInvoker(metadata);
            var ctx = BenchmarkContext.Empty;

            sut.InvokePerfSetup(ctx);
            // Should complete without exception
            sut.InvokePerfCleanup(ctx);

            Assert.Equal(1, SimpleBenchmarkClass.CleanupCounter);
            // SimpleBenchmarkClass doesn't implement IDisposable; cleanup ran, no Dispose side-effect
        }

        [Fact]
        public void InvokePerfCleanup_TransientFailure_InCleanupAction_Propagates()
        {
            var metadata = CreateMetadata<ThrowingCleanupBenchmarkClass>();
            var sut = new ReflectionBenchmarkInvoker(metadata);
            var ctx = BenchmarkContext.Empty;

            sut.InvokePerfSetup(ctx);

            var ex = Assert.Throws<InvalidOperationException>(() => sut.InvokePerfCleanup(ctx));
            Assert.Equal("Cleanup failed!", ex.Message);
        }

        // ScenarioId: SCN-78817975
        [Fact]
        public void InvokeRun_HappyPath()
        {
            SimpleBenchmarkClass.RunCounter = 0;

            var metadata = CreateMetadata<SimpleBenchmarkClass>();
            var sut = new ReflectionBenchmarkInvoker(metadata);
            var ctx = BenchmarkContext.Empty;

            sut.InvokePerfSetup(ctx);
            sut.InvokeRun(ctx);

            Assert.Equal(1, SimpleBenchmarkClass.RunCounter);
        }

        [Fact]
        public void BenchmarkName_ContainsClassAndMethodName()
        {
            var metadata = CreateMetadata<SimpleBenchmarkClass>();
            var sut = new ReflectionBenchmarkInvoker(metadata);

            Assert.NotNull(sut.BenchmarkName);
            Assert.Contains("SimpleBenchmarkClass", sut.BenchmarkName);
            Assert.Contains("Run", sut.BenchmarkName);
        }
    }
}
