// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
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
    public class BenchmarkTests
    {
        private static BenchmarkSettings CreateSettings(
            TestMode testMode = TestMode.Measurement,
            RunMode runMode = RunMode.Iterations,
            int iterations = 1)
        {
            var setting = new GcBenchmarkSetting(GcMetric.TotalCollections, GcGeneration.Gen0, AssertionType.Total, Assertion.Empty);
            var metricName = setting.MetricName;
            var collectors = new Dictionary<MetricName, MetricsCollectorSelector>
            {
                { metricName, new GcCollectionsSelector() }
            };

            return new BenchmarkSettings(
                testMode,
                runMode,
                iterations,
                1000,
                new[] { (IBenchmarkSetting)setting },
                collectors
            )
            { SkipWarmups = true };
        }

        private static Mock<IBenchmarkInvoker> CreateInvokerMock(string benchmarkName = "TestBenchmark")
        {
            var mock = new Mock<IBenchmarkInvoker>();
            mock.Setup(x => x.BenchmarkName).Returns(benchmarkName);
            mock.Setup(x => x.InvokePerfSetup(It.IsAny<BenchmarkContext>())).Verifiable();
            mock.Setup(x => x.InvokePerfSetup(It.IsAny<long>(), It.IsAny<BenchmarkContext>())).Verifiable();
            mock.Setup(x => x.InvokeRun(It.IsAny<BenchmarkContext>())).Verifiable();
            mock.Setup(x => x.InvokePerfCleanup(It.IsAny<BenchmarkContext>())).Verifiable();
            return mock;
        }

        private static Mock<IBenchmarkOutput> CreateOutputMock()
        {
            var mock = new Mock<IBenchmarkOutput>();
            mock.Setup(x => x.WriteRun(It.IsAny<BenchmarkRunReport>(), It.IsAny<bool>())).Verifiable();
            mock.Setup(x => x.WriteBenchmark(It.IsAny<BenchmarkFinalResults>())).Verifiable();
            mock.Setup(x => x.Warning(It.IsAny<string>())).Verifiable();
            mock.Setup(x => x.Error(It.IsAny<Exception>(), It.IsAny<string>())).Verifiable();
            return mock;
        }

        private static Mock<IBenchmarkAssertionRunner> CreateAssertionRunnerMock()
        {
            var mock = new Mock<IBenchmarkAssertionRunner>();
            mock.Setup(x => x.RunAssertions(It.IsAny<BenchmarkSettings>(), It.IsAny<BenchmarkResults>()))
                .Returns(new List<AssertionResult>());
            return mock;
        }

        // ScenarioId: SCN-2b7c84e9
        [Fact]
        public void Run_HappyPath()
        {
            var settings = CreateSettings(TestMode.Measurement, RunMode.Iterations, 1);
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);

            benchmark.Run();

            Assert.Equal("TestBenchmark", benchmark.BenchmarkName);
            invokerMock.Verify(x => x.InvokeRun(It.IsAny<BenchmarkContext>()), Times.AtLeastOnce());
        }

        // ScenarioId: SCN-e5232f7c
        [Fact]
        public void Run_While_PendingIterations_Gt0_And_NotFaulted_True()
        {
            var settings = CreateSettings(TestMode.Measurement, RunMode.Iterations, 2);
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();

            invokerMock.Verify(x => x.InvokeRun(It.IsAny<BenchmarkContext>()), Times.AtLeastOnce());
            outputMock.Verify(x => x.Warning(It.IsAny<string>()), Times.Never());
        }

        // ScenarioId: SCN-e49cf92c
        [Fact]
        public void Run_While_PendingIterations_Gt0_False()
        {
            var settings = CreateSettings(TestMode.Measurement, RunMode.Iterations, 1);
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();

            Assert.Equal(1, benchmark.CompletedRuns.Count);
            assertionMock.Verify(x => x.RunAssertions(It.IsAny<BenchmarkSettings>(), It.IsAny<BenchmarkResults>()), Times.Never());
        }

        // ScenarioId: SCN-29e8996f
        [Fact]
        public void Run_While_MCDC_AllTrue()
        {
            var settings = CreateSettings(TestMode.Measurement, RunMode.Iterations, 2);
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();

            Assert.Equal(2, benchmark.CompletedRuns.Count);
            outputMock.Verify(x => x.Warning(It.IsAny<string>()), Times.Never());
        }

        // ScenarioId: SCN-a6b6231b
        [Fact]
        public void Run_While_MCDC_False_Via_Op1()
        {
            var settings = CreateSettings(TestMode.Measurement, RunMode.Iterations, 1);
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();

            Assert.Equal(1, benchmark.CompletedRuns.Count);
            outputMock.Verify(x => x.Warning(It.IsAny<string>()), Times.Never());
        }

        // ScenarioId: SCN-a770cef6
        [Fact]
        public void Run_While_MCDC_False_Via_Op2_IsFaulted()
        {
            var settings = CreateSettings(TestMode.Measurement, RunMode.Iterations, 3);
            var invokerMock = new Mock<IBenchmarkInvoker>();
            invokerMock.Setup(x => x.BenchmarkName).Returns("TestBenchmark");
            invokerMock.Setup(x => x.InvokePerfSetup(It.IsAny<BenchmarkContext>())).Verifiable();
            invokerMock.Setup(x => x.InvokePerfSetup(It.IsAny<long>(), It.IsAny<BenchmarkContext>())).Verifiable();
            invokerMock.Setup(x => x.InvokeRun(It.IsAny<BenchmarkContext>()))
                .Throws(new InvalidOperationException("Forced fault"));
            invokerMock.Setup(x => x.InvokePerfCleanup(It.IsAny<BenchmarkContext>())).Verifiable();

            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();

            outputMock.Verify(x => x.Warning(It.Is<string>(s => s.Contains("TestBenchmark"))), Times.Once());
            assertionMock.Verify(x => x.RunAssertions(It.IsAny<BenchmarkSettings>(), It.IsAny<BenchmarkResults>()), Times.Never());
        }

        // ScenarioId: SCN-4a91a3d6
        [Fact]
        public void Run_While_PendingIterations_ExactlyZero_AtBoundary()
        {
            var settings = CreateSettings(TestMode.Measurement, RunMode.Iterations, 1);
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();

            Assert.Equal(1, benchmark.CompletedRuns.Count);
            outputMock.Verify(x => x.Warning(It.IsAny<string>()), Times.Never());
        }

        // ScenarioId: SCN-cef4d7e7
        [Fact]
        public void Run_If_CurrentRun_IsFaulted_True()
        {
            var settings = CreateSettings(TestMode.Measurement, RunMode.Iterations, 1);
            var invokerMock = new Mock<IBenchmarkInvoker>();
            invokerMock.Setup(x => x.BenchmarkName).Returns("FaultedBenchmark");
            invokerMock.Setup(x => x.InvokePerfSetup(It.IsAny<BenchmarkContext>())).Verifiable();
            invokerMock.Setup(x => x.InvokePerfSetup(It.IsAny<long>(), It.IsAny<BenchmarkContext>())).Verifiable();
            invokerMock.Setup(x => x.InvokeRun(It.IsAny<BenchmarkContext>()))
                .Throws(new InvalidOperationException("Forced fault"));
            invokerMock.Setup(x => x.InvokePerfCleanup(It.IsAny<BenchmarkContext>())).Verifiable();

            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();

            outputMock.Verify(x => x.Warning(It.Is<string>(s => s.Contains("FaultedBenchmark"))), Times.Once());
            outputMock.Verify(x => x.WriteBenchmark(It.IsAny<BenchmarkFinalResults>()), Times.Never());
        }

        // ScenarioId: SCN-a2e00791
        [Fact]
        public void Run_If_CurrentRun_IsFaulted_False()
        {
            var settings = CreateSettings(TestMode.Measurement, RunMode.Iterations, 1);
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();

            outputMock.Verify(x => x.Warning(It.IsAny<string>()), Times.Never());
        }

        // ScenarioId: SCN-96d28c5b
        [Fact]
        public void Run_Propagates_Dependency_Failure()
        {
            var settings = CreateSettings(TestMode.Measurement, RunMode.Iterations, 1);
            var invokerMock = new Mock<IBenchmarkInvoker>();
            invokerMock.Setup(x => x.BenchmarkName).Returns("TestBenchmark");
            invokerMock.Setup(x => x.InvokePerfSetup(It.IsAny<BenchmarkContext>())).Verifiable();
            invokerMock.Setup(x => x.InvokePerfSetup(It.IsAny<long>(), It.IsAny<BenchmarkContext>())).Verifiable();
            invokerMock.Setup(x => x.InvokeRun(It.IsAny<BenchmarkContext>()))
                .Throws(new TimeoutException("Simulated timeout"));
            invokerMock.Setup(x => x.InvokePerfCleanup(It.IsAny<BenchmarkContext>())).Verifiable();

            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();

            outputMock.Verify(x => x.Error(It.IsAny<Exception>(), It.IsAny<string>()), Times.AtLeastOnce());
            outputMock.Verify(x => x.WriteBenchmark(It.IsAny<BenchmarkFinalResults>()), Times.Never());
        }

        // ScenarioId: SCN-e9da83a1
        [Fact]
        public void Shutdown_HappyPath()
        {
            var settings = CreateSettings();
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);

            Assert.False(benchmark.ShutdownCalled);
            benchmark.Shutdown();
            Assert.True(benchmark.ShutdownCalled);
        }

        // ScenarioId: SCN-c04be519
        [Fact]
        public void PrepareForRun_HappyPath()
        {
            Benchmark.PrepareForRun();
            // Completed without exception
            Assert.True(true);
        }

        // ScenarioId: SCN-1ecd991f
        [Fact]
        public void CompileResults_HappyPath()
        {
            var settings = CreateSettings(TestMode.Measurement, RunMode.Iterations, 1);
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();

            var results = benchmark.CompileResults();

            Assert.NotNull(results);
            Assert.Equal("TestBenchmark", results.BenchmarkName);
            Assert.NotNull(results.Settings);
        }

        // ScenarioId: SCN-9719f31d
        [Fact]
        public void AssertResults_HappyPath()
        {
            var settings = CreateSettings(TestMode.Test, RunMode.Iterations, 1);
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            assertionMock.Setup(x => x.RunAssertions(It.IsAny<BenchmarkSettings>(), It.IsAny<BenchmarkResults>()))
                .Returns(new List<AssertionResult>());

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();

            var results = benchmark.CompileResults();
            var finalResults = benchmark.AssertResults(results);

            Assert.NotNull(finalResults);
            Assert.NotNull(finalResults.Data);
            Assert.NotNull(finalResults.AssertionResults);
            assertionMock.Verify(
                x => x.RunAssertions(
                    It.Is<BenchmarkSettings>(s => s == settings),
                    It.IsAny<BenchmarkResults>()),
                Times.Once());
        }

        // ScenarioId: SCN-67bebdad
        [Fact]
        public void Finish_HappyPath()
        {
            var settings = CreateSettings(TestMode.Test, RunMode.Iterations, 1);
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            assertionMock.Setup(x => x.RunAssertions(It.IsAny<BenchmarkSettings>(), It.IsAny<BenchmarkResults>()))
                .Returns(new List<AssertionResult>());
            outputMock.Setup(x => x.WriteBenchmark(It.IsAny<BenchmarkFinalResults>())).Verifiable();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();
            benchmark.Finish();

            outputMock.Verify(x => x.WriteBenchmark(It.IsAny<BenchmarkFinalResults>()), Times.Once());
            Assert.True(benchmark.AllAssertsPassed);
        }

        [Fact]
        public void Benchmark_Constructor_SetsProperties()
        {
            var settings = CreateSettings();
            var invokerMock = CreateInvokerMock("MyBenchmark");
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);

            Assert.Equal("MyBenchmark", benchmark.BenchmarkName);
            Assert.Equal(settings, benchmark.Settings);
            Assert.NotNull(benchmark.CompletedRuns);
            Assert.False(benchmark.ShutdownCalled);
        }

        [Fact]
        public void Benchmark_AllAssertsPassed_TrueAfterFinishWithNoFailures()
        {
            var settings = CreateSettings(TestMode.Test, RunMode.Iterations, 1);
            var invokerMock = CreateInvokerMock();
            var outputMock = CreateOutputMock();
            var assertionMock = CreateAssertionRunnerMock();

            assertionMock.Setup(x => x.RunAssertions(It.IsAny<BenchmarkSettings>(), It.IsAny<BenchmarkResults>()))
                .Returns(new List<AssertionResult>());

            var benchmark = new Benchmark(settings, invokerMock.Object, outputMock.Object, assertionMock.Object);
            benchmark.Run();
            benchmark.Finish();

            Assert.True(benchmark.AllAssertsPassed);
            outputMock.Verify(x => x.WriteBenchmark(It.IsAny<BenchmarkFinalResults>()), Times.Once());
        }
    }
}
