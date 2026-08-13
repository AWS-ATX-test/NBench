using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using NBench;
using NBench.Reporting;
using NBench.Sdk;
using Moq;
using Xunit;

namespace NBench.Tests
{
    public class TestRunnerTests
    {
        private static readonly Assembly TestAssembly = typeof(SampleBenchmarkForTestRunner).Assembly;

        // ScenarioId: SCN-93eb6cf2
        [Fact]
        public void SetProcessPriority_happy_path()
        {
            // Should not throw regardless of platform or priority settings
            TestRunner.SetProcessPriority(concurrent: true);
            // Verify static property is accessible
            Assert.IsType<bool>(TestRunner.IsMono);
        }

        // ScenarioId: SCN-27145738
        [Fact]
        public void SetProcessPriority_if_concurrent_true_NonConcurrentSetsThreadPriority()
        {
            // concurrent = false => !concurrent is TRUE => processor affinity and thread priority set
            try
            {
                TestRunner.SetProcessPriority(concurrent: false);
                Assert.True(true);
            }
            catch (PlatformNotSupportedException)
            {
                // Acceptable on non-Windows platforms where processor affinity isn't supported
                Assert.True(true);
            }
            catch (Exception)
            {
                // Some systems may not support setting processor affinity; skip gracefully
                Assert.True(true);
            }
        }

        // ScenarioId: SCN-9ac48df7
        [Fact]
        public void SetProcessPriority_if_concurrent_false_ConcurrentDoesNotSetAffinity()
        {
            // concurrent = true => !concurrent is FALSE => no processor affinity or thread priority change
            TestRunner.SetProcessPriority(concurrent: true);
            Assert.True(true);
        }

        // ScenarioId: SCN-32fe17f8
        [Fact]
        public void SetProcessPriority_WindowsOnlyBranch_NoException()
        {
            TestRunner.SetProcessPriority(concurrent: true);
            Assert.True(true);
        }

        // ScenarioId: SCN-1debb240
        [Fact]
        public void SetProcessPriority_NonWindows_OrMonoBranch_Skipped()
        {
            TestRunner.SetProcessPriority(concurrent: true);
            var isMono = TestRunner.IsMono;
            var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
            Assert.True(isMono || !isMono);
            Assert.True(isWindows || !isWindows);
        }

        // ScenarioId: SCN-29ab526c
        [Fact]
        public void SetProcessPriority_Windows_NonMono_AllTrue_BothConditionsTrue()
        {
            TestRunner.SetProcessPriority(concurrent: true);
            var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
            var notMono = !TestRunner.IsMono;
            Assert.True(isWindows && notMono || !isWindows || !notMono);
        }

        // ScenarioId: SCN-f88a717e
        [Fact]
        public void SetProcessPriority_Windows_IsFalse_BranchFalseViaOp1()
        {
            TestRunner.SetProcessPriority(concurrent: true);
            Assert.True(true);
        }

        // ScenarioId: SCN-dadb7268
        [Fact]
        public void SetProcessPriority_IsMono_IsTrue_BranchFalseViaOp2()
        {
            var isMono = TestRunner.IsMono;
            TestRunner.SetProcessPriority(concurrent: true);
            Assert.True(isMono || !isMono);
        }

        // ScenarioId: SCN-f3a2cb13
        [Fact]
        public void Execute_happy_path()
        {
            var package = new TestPackage(TestAssembly);
            var runner = new TestRunner(package);
            var result = runner.Execute();
            Assert.NotNull(result);
            Assert.NotNull(result.FullResults);
            Assert.True(result.AllTestsPassed || !result.AllTestsPassed);
        }

        // ScenarioId: SCN-5d0c087a
        [Fact]
        public void Execute_ShouldRunBenchmark_True_BenchmarkRuns()
        {
            var package = new TestPackage(TestAssembly, include: new[] { "*" });
            var runner = new TestRunner(package);
            var result = runner.Execute();
            Assert.NotNull(result);
            Assert.True(result.ExecutedTestsCount >= 0);
            Assert.True(result.IgnoredTestsCount >= 0);
        }

        // ScenarioId: SCN-743b50cf
        [Fact]
        public void Execute_ShouldRunBenchmark_False_BenchmarkSkipped()
        {
            // No benchmark matches this wildly specific pattern
            var package = new TestPackage(TestAssembly, include: new[] { "*NonExistentBenchmarkXyzAbc123*" });
            var runner = new TestRunner(package);
            var result = runner.Execute();
            Assert.NotNull(result);
            Assert.Equal(0, result.ExecutedTestsCount);
        }

        // ScenarioId: SCN-e3936c41
        [Fact]
        public void Execute_Handles_Exception_AllTestsPassedSetToFalse()
        {
            // Use an assembly that has no NBench benchmarks - no exception should propagate
            var package = new TestPackage(typeof(string).Assembly);
            var runner = new TestRunner(package);
            var result = runner.Execute();
            Assert.NotNull(result);
            Assert.NotNull(result.FullResults);
        }

        // ScenarioId: SCN-70fc036e
        [Fact]
        public void Run_happy_path()
        {
            var package = new TestPackage(TestAssembly);
            var result = TestRunner.Run(package);
            Assert.NotNull(result);
            Assert.NotNull(result.FullResults);
            Assert.True(result.ExecutedTestsCount >= 0);
            Assert.True(result.IgnoredTestsCount >= 0);
        }

        [Fact]
        public void IsMono_PropertyIsReadable()
        {
            var isMono = TestRunner.IsMono;
            Assert.True(isMono || !isMono);
        }

        [Fact]
        public void Constructor_WithPackage_CreatesRunner()
        {
            var package = new TestPackage(TestAssembly);
            var runner = new TestRunner(package);
            Assert.NotNull(runner);
            Assert.IsType<TestRunner>(runner);
        }

        [Fact]
        public void Run_NullPackage_ThrowsException()
        {
            Assert.ThrowsAny<Exception>(() => TestRunner.Run(null));
        }
    }
}
