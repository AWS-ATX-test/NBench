using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using NBench.Reporting;
using NBench.Sdk;
using Moq;
using Xunit;

namespace NBench.Tests
{
    public class TestPackageTests
    {
        private static readonly Assembly TestAssembly = typeof(TestPackageTests).Assembly;

        // ScenarioId: SCN-ec7174ad
        [Fact]
        public void AddExclude_happy_path()
        {
            var package = new TestPackage(TestAssembly);
            var result = package.AddExclude("*SomePattern*");
            // AddExclude returns 'this' for fluent chaining
            Assert.Same(package, result);
            // Verify the exclude was registered by checking ShouldRunBenchmark excludes matching names
            var shouldRun = package.ShouldRunBenchmark("SomePattern_Benchmark");
            Assert.False(shouldRun);
        }

        // ScenarioId: SCN-6c79c1ea
        [Fact]
        public void AddExclude_NullOrEmpty_defensive_guards()
        {
            var package = new TestPackage(TestAssembly);
            // Passing null should be silently ignored
            var resultNull = package.AddExclude(null);
            Assert.Same(package, resultNull);

            // Passing empty string should be silently ignored
            var resultEmpty = package.AddExclude("");
            Assert.Same(package, resultEmpty);

            // Without exclude patterns, all benchmarks should run (include is "*" by default)
            var shouldRun = package.ShouldRunBenchmark("AnyBenchmark");
            Assert.True(shouldRun);
        }

        // ScenarioId: SCN-526ac1ca
        [Fact]
        public void AddInclude_happy_path()
        {
            var package = new TestPackage(TestAssembly);
            var result = package.AddInclude("*MyBenchmark*");
            Assert.Same(package, result);
            // Only matching benchmark should run
            Assert.True(package.ShouldRunBenchmark("MyBenchmark_Test"));
            Assert.False(package.ShouldRunBenchmark("OtherBenchmark"));
        }

        // ScenarioId: SCN-ccb80230
        [Fact]
        public void AddInclude_NullOrEmpty_defensive_guards()
        {
            var package = new TestPackage(TestAssembly);
            // Pass null — should be silently ignored
            var resultNull = package.AddInclude(null);
            Assert.Same(package, resultNull);

            // Pass empty string — should be silently ignored
            var resultEmpty = package.AddInclude("");
            Assert.Same(package, resultEmpty);

            // No include patterns added => defaults to "*" => everything should run
            var shouldRun = package.ShouldRunBenchmark("AnyBenchmark");
            Assert.True(shouldRun);
        }

        // ScenarioId: SCN-e126aa50
        [Fact]
        public void AddOutput_happy_path()
        {
            var package = new TestPackage(TestAssembly);
            var mockOutput = new Mock<IBenchmarkOutput>();
            var result = package.AddOutput(mockOutput.Object);
            Assert.Same(package, result);
            Assert.Contains(mockOutput.Object, package.OutputTargets);
            Assert.Equal(1, package.OutputTargets.Count);
        }

        [Fact]
        public void AddOutput_MultipleOutputs_AllAdded()
        {
            var package = new TestPackage(TestAssembly);
            var output1 = new Mock<IBenchmarkOutput>().Object;
            var output2 = new Mock<IBenchmarkOutput>().Object;
            package.AddOutput(output1);
            package.AddOutput(output2);
            Assert.Equal(2, package.OutputTargets.Count);
            Assert.Contains(output1, package.OutputTargets);
            Assert.Contains(output2, package.OutputTargets);
        }

        // ScenarioId: SCN-c49a3f1b
        [Fact]
        public void ShouldRunBenchmark_happy_path()
        {
            var package = new TestPackage(TestAssembly);
            // Default: no include = all included, no exclude = nothing excluded => should run
            var shouldRun = package.ShouldRunBenchmark("MyNamespace.MyClass+MyBenchmark");
            Assert.True(shouldRun);
        }

        [Fact]
        public void ShouldRunBenchmark_WithInclude_OnlyMatchingBenchmarkRuns()
        {
            var package = new TestPackage(TestAssembly, include: new[] { "*SpecialBench*" });
            Assert.True(package.ShouldRunBenchmark("SpecialBench"));
            Assert.False(package.ShouldRunBenchmark("RegularBench"));
        }

        [Fact]
        public void ShouldRunBenchmark_WithExclude_MatchingBenchmarkSkipped()
        {
            var package = new TestPackage(TestAssembly, exclude: new[] { "*Slow*" });
            Assert.False(package.ShouldRunBenchmark("SlowBenchmark"));
            Assert.True(package.ShouldRunBenchmark("FastBenchmark"));
        }

        [Fact]
        public void ShouldRunBenchmark_WithIncludeAndExclude_ExcludeTakesPrecedence()
        {
            var package = new TestPackage(TestAssembly, include: new[] { "*Bench*" }, exclude: new[] { "*Slow*" });
            // Matches include but also matches exclude => should NOT run
            Assert.False(package.ShouldRunBenchmark("SlowBench"));
            // Matches include but not exclude => should run
            Assert.True(package.ShouldRunBenchmark("FastBench"));
        }

        // ScenarioId: SCN-eb4e4bfb
        [Fact]
        public void BuildPattern_happy_path()
        {
            var pattern = TestPackage.BuildPattern("*MyTest*");
            Assert.NotNull(pattern);
            Assert.IsType<Regex>(pattern);
            Assert.True(pattern.IsMatch("MyTest_Benchmark"));
            Assert.True(pattern.IsMatch("SomePrefixMyTestSuffix"));
            Assert.False(pattern.IsMatch("OtherBenchmark"));
        }

        [Fact]
        public void BuildPattern_WildcardStar_MatchesAnything()
        {
            var pattern = TestPackage.BuildPattern("*");
            Assert.True(pattern.IsMatch("anything"));
            Assert.True(pattern.IsMatch(""));
        }

        [Fact]
        public void BuildPattern_QuestionMark_MatchesSingleChar()
        {
            var pattern = TestPackage.BuildPattern("Test?Bench");
            Assert.True(pattern.IsMatch("TestABench"));
            Assert.True(pattern.IsMatch("TestXBench"));
            Assert.False(pattern.IsMatch("TestABBench"));
            Assert.False(pattern.IsMatch("TestBench"));
        }

        [Fact]
        public void Constructor_WithMultipleAssemblies_SetsTestAssemblies()
        {
            var assemblies = new List<Assembly> { TestAssembly, typeof(string).Assembly };
            var package = new TestPackage(assemblies);
            Assert.Equal(2, package.TestAssemblies.Count);
        }

        [Fact]
        public void Constructor_WithNullAssembly_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new TestPackage((Assembly)null));
        }
    }
}
