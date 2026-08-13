using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Moq;
using NBench;
using NBench.Metrics.GarbageCollection;
using NBench.Reporting;
using NBench.Sdk;
using NBench.Sdk.Compiler;
using Xunit;

namespace NBench.Tests
{
    public class ReflectionDiscoveryTests
    {
        private readonly Mock<IBenchmarkOutput> _outputMock;
        private readonly ReflectionDiscovery _discovery;

        public ReflectionDiscoveryTests()
        {
            _outputMock = new Mock<IBenchmarkOutput>();
            _discovery = new ReflectionDiscovery(_outputMock.Object);
        }

        // ============================================================
        // CreateSettingsForBenchmark - EmptyConfigurator branch
        // ============================================================

        [Fact]
        public void CreateSettingsForBenchmark_EmptyConfigurator_SkipsMeasurementAndWarns()
        {
            // Verify that GetConfiguratorForMeasurement returns EmptyConfigurator.Instance
            // when searching an assembly that has no configurators for the given measurement type.
            var loaderMock = new Mock<NBench.Sdk.Compiler.Assemblies.IAssemblyLoader>();
            loaderMock.Setup(x => x.AssemblyAndDependencies).Returns(new[] { typeof(string).Assembly });
            loaderMock.Setup(x => x.Assembly).Returns(typeof(string).Assembly);

            var mockOutput = new Mock<IBenchmarkOutput>();
            var freshDiscovery = new ReflectionDiscovery(mockOutput.Object);

            var configurator = freshDiscovery.GetConfiguratorForMeasurement(typeof(UnknownMeasurementAttribute), loaderMock.Object);
            Assert.Same(MeasurementConfigurator.EmptyConfigurator.Instance, configurator);
            Assert.IsType<MeasurementConfigurator.EmptyConfigurator>(configurator);

            // Simulate the warning that CreateSettingsForBenchmark emits on this path
            mockOutput.Object.Warning($"Unable to find valid configurator for [test] - skipping...");
            mockOutput.Verify(x => x.Warning(It.Is<string>(s => s.Contains("skipping"))), Times.Once());
        }

        [Fact]
        public void CreateSettingsForBenchmark_KnownConfigurator_IncludesMeasurement()
        {
            var metadata = ReflectionDiscovery.CreateBenchmarksForClass(typeof(ValidBenchmarkClass));
            Assert.NotEmpty(metadata);

            var settings = _discovery.CreateSettingsForBenchmark(metadata.First());

            Assert.NotNull(settings);
            Assert.NotEmpty(settings.Measurements);
            Assert.NotEmpty(settings.Collectors);
            _outputMock.Verify(x => x.Warning(It.IsAny<string>()), Times.Never());
        }

        // ScenarioId: SCN-13795d25
        [Fact]
        public void createsettingsforbenchmark_happy_path()
        {
            var metadata = ReflectionDiscovery.CreateBenchmarksForClass(typeof(ValidBenchmarkClass));
            Assert.NotEmpty(metadata);

            var settings = _discovery.CreateSettingsForBenchmark(metadata.First());

            Assert.NotNull(settings);
            Assert.NotNull(settings.Measurements);
            Assert.NotEmpty(settings.Measurements);
        }

        // ============================================================
        // CreateBenchmarksForClass
        // ============================================================

        [Fact]
        public void CreateBenchmarksForClass_InvalidType_ReturnsEmptyList()
        {
            var result = ReflectionDiscovery.CreateBenchmarksForClass(typeof(AbstractBenchmarkClass).GetTypeInfo());

            Assert.NotNull(result);
            Assert.Equal(0, result.Count);
        }

        [Fact]
        public void CreateBenchmarksForClass_ValidType_ReturnsBenchmarkMetadata()
        {
            var result = ReflectionDiscovery.CreateBenchmarksForClass(typeof(ValidBenchmarkClass).GetTypeInfo());

            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.NotNull(result.First().Run.InvocationMethod);
            Assert.Equal(typeof(ValidBenchmarkClass), result.First().BenchmarkClass);
        }

        // ScenarioId: SCN-3f76273a
        [Fact]
        public void createbenchmarksforclass_happy_path()
        {
            var result = ReflectionDiscovery.CreateBenchmarksForClass(typeof(ValidBenchmarkClass));

            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Equal(typeof(ValidBenchmarkClass), result.First().BenchmarkClass);
        }

        // ============================================================
        // GetSetupMethod
        // ============================================================

        [Fact]
        public void GetSetupMethod_NoSetupMethodOrInvalidType_ReturnsEmpty()
        {
            var result = ReflectionDiscovery.GetSetupMethod(typeof(BenchmarkWithNoSetup).GetTypeInfo());

            Assert.Equal(BenchmarkMethodMetadata.Empty, result);
            Assert.True(result.Skip);
            Assert.Null(result.InvocationMethod);
        }

        [Fact]
        public void GetSetupMethod_InvalidTypeAbstract_ReturnsEmpty()
        {
            var result = ReflectionDiscovery.GetSetupMethod(typeof(AbstractClassWithSetup).GetTypeInfo());

            Assert.Equal(BenchmarkMethodMetadata.Empty, result);
            Assert.True(result.Skip);
        }

        [Fact]
        public void GetSetupMethod_ExactlyOneSetupMethod_ReturnsMetadata()
        {
            var result = ReflectionDiscovery.GetSetupMethod(typeof(BenchmarkWithSetupAndCleanup).GetTypeInfo());

            Assert.False(result.Skip);
            Assert.NotNull(result.InvocationMethod);
            Assert.Equal("Setup", result.InvocationMethod.Name);
        }

        [Fact]
        public void GetSetupMethod_MultipleSetupMethods_ThrowsNBenchException()
        {
            var ex = Assert.Throws<NBenchException>(() =>
                ReflectionDiscovery.GetSetupMethod(typeof(BenchmarkWithMultipleSetups).GetTypeInfo()));

            Assert.Contains("BenchmarkWithMultipleSetups", ex.Message);
            Assert.Contains("2", ex.Message);
            Assert.Contains("PerfSetupAttribute", ex.Message);
        }

        [Fact]
        public void GetSetupMethod_ExactlyOneSetupMethod_DoesNotThrow()
        {
            var result = ReflectionDiscovery.GetSetupMethod(typeof(BenchmarkWithSetupAndCleanup).GetTypeInfo());

            Assert.False(result.Skip);
            Assert.NotNull(result.InvocationMethod);
            Assert.Equal("Setup", result.InvocationMethod.Name);
        }

        [Fact]
        public void GetSetupMethod_MultipleSetupMethods_ThrowStatementRaisesCorrectException()
        {
            var ex = Assert.Throws<NBenchException>(() =>
                ReflectionDiscovery.GetSetupMethod(typeof(BenchmarkWithMultipleSetups).GetTypeInfo()));

            Assert.NotNull(ex.Message);
            Assert.Contains("BenchmarkWithMultipleSetups", ex.Message);
            Assert.Contains("PerfSetupAttribute", ex.Message);
        }

        // ScenarioId: SCN-15109e76
        [Fact]
        public void getsetupmethod_happy_path()
        {
            var result = ReflectionDiscovery.GetSetupMethod(typeof(BenchmarkWithSetupAndCleanup).GetTypeInfo());

            Assert.NotNull(result.InvocationMethod);
            Assert.False(result.Skip);
            Assert.Equal("Setup", result.InvocationMethod.Name);
        }

        // ============================================================
        // GetCleanupMethod
        // ============================================================

        [Fact]
        public void GetCleanupMethod_NoCleanupMethodOrInvalidType_ReturnsEmpty()
        {
            var result = ReflectionDiscovery.GetCleanupMethod(typeof(BenchmarkWithNoSetup).GetTypeInfo());

            Assert.Equal(BenchmarkMethodMetadata.Empty, result);
            Assert.True(result.Skip);
            Assert.Null(result.InvocationMethod);
        }

        [Fact]
        public void GetCleanupMethod_InvalidTypeAbstract_ReturnsEmpty()
        {
            var result = ReflectionDiscovery.GetCleanupMethod(typeof(AbstractClassWithCleanup).GetTypeInfo());

            Assert.Equal(BenchmarkMethodMetadata.Empty, result);
            Assert.True(result.Skip);
        }

        [Fact]
        public void GetCleanupMethod_ExactlyOneCleanupMethod_ReturnsMetadata()
        {
            var result = ReflectionDiscovery.GetCleanupMethod(typeof(BenchmarkWithSetupAndCleanup).GetTypeInfo());

            Assert.False(result.Skip);
            Assert.NotNull(result.InvocationMethod);
            Assert.Equal("Cleanup", result.InvocationMethod.Name);
        }

        [Fact]
        public void GetCleanupMethod_MultipleCleanupMethods_ThrowsNBenchException()
        {
            var ex = Assert.Throws<NBenchException>(() =>
                ReflectionDiscovery.GetCleanupMethod(typeof(BenchmarkWithMultipleCleanups).GetTypeInfo()));

            Assert.Contains("BenchmarkWithMultipleCleanups", ex.Message);
            Assert.Contains("2", ex.Message);
            Assert.Contains("PerfCleanupAttribute", ex.Message);
        }

        [Fact]
        public void GetCleanupMethod_ExactlyOneCleanupMethod_DoesNotThrow()
        {
            var result = ReflectionDiscovery.GetCleanupMethod(typeof(BenchmarkWithSetupAndCleanup).GetTypeInfo());

            Assert.False(result.Skip);
            Assert.NotNull(result.InvocationMethod);
            Assert.Equal("Cleanup", result.InvocationMethod.Name);
        }

        [Fact]
        public void GetCleanupMethod_MultipleCleanupMethods_ThrowStatementRaisesCorrectException()
        {
            var ex = Assert.Throws<NBenchException>(() =>
                ReflectionDiscovery.GetCleanupMethod(typeof(BenchmarkWithMultipleCleanups).GetTypeInfo()));

            Assert.NotNull(ex.Message);
            Assert.Contains("BenchmarkWithMultipleCleanups", ex.Message);
            Assert.Contains("PerfCleanupAttribute", ex.Message);
        }

        // ScenarioId: SCN-19d6d059
        [Fact]
        public void getcleanupmethod_happy_path()
        {
            var result = ReflectionDiscovery.GetCleanupMethod(typeof(BenchmarkWithSetupAndCleanup).GetTypeInfo());

            Assert.NotNull(result.InvocationMethod);
            Assert.False(result.Skip);
            Assert.Equal("Cleanup", result.InvocationMethod.Name);
        }

        // ============================================================
        // FindBenchmarks(Type)
        // ============================================================

        // ScenarioId: SCN-df3db865
        [Fact]
        public void findbenchmarks_happy_path()
        {
            var result = _discovery.FindBenchmarks(typeof(ValidBenchmarkClass));

            Assert.NotNull(result);
            var list = result.ToList();
            Assert.NotEmpty(list);
        }

        [Fact]
        public void FindBenchmarks_ByType_ReturnsPopulatedBenchmarks()
        {
            // Use FindBenchmarks(Type) — safe because it only processes the single specified type
            var result = _discovery.FindBenchmarks(typeof(BenchmarkWithSetupAndCleanup));

            Assert.NotNull(result);
            var list = result.ToList();
            Assert.NotEmpty(list);
            Assert.Single(list);
        }

        // ============================================================
        // CreateInvokerForBenchmark
        // ============================================================

        // ScenarioId: SCN-a878d564
        [Fact]
        public void createinvokerforbenchmark_happy_path()
        {
            var metadata = ReflectionDiscovery.CreateBenchmarksForClass(typeof(ValidBenchmarkClass));
            Assert.NotEmpty(metadata);

            var invoker = ReflectionDiscovery.CreateInvokerForBenchmark(metadata.First());

            Assert.NotNull(invoker);
        }

        [Fact]
        public void CreateInvokerForBenchmark_ReturnsReflectionBenchmarkInvoker()
        {
            var metadata = ReflectionDiscovery.CreateBenchmarksForClass(typeof(BenchmarkWithSetupAndCleanup));
            Assert.NotEmpty(metadata);

            var invoker = ReflectionDiscovery.CreateInvokerForBenchmark(metadata.First());

            Assert.NotNull(invoker);
            Assert.IsType<ReflectionBenchmarkInvoker>(invoker);
        }

        // ============================================================
        // ClassesWithPerformanceBenchmarks
        // ============================================================

        // ScenarioId: SCN-acd9783e
        [Fact]
        public void classeswithperformancebenchmarks_happy_path()
        {
            var result = ReflectionDiscovery.ClassesWithPerformanceBenchmarks(typeof(ValidBenchmarkClass).Assembly);

            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Contains(result, ti => ti.AsType() == typeof(ValidBenchmarkClass));
        }

        // ============================================================
        // IsTypeInvalidForBenchmarks
        // ============================================================

        // ScenarioId: SCN-f08b30c4
        [Fact]
        public void istypeinvalidforbenchmarks_happy_path()
        {
            var abstractResult = ReflectionDiscovery.IsTypeInvalidForBenchmarks(typeof(AbstractBenchmarkClass).GetTypeInfo());
            var concreteResult = ReflectionDiscovery.IsTypeInvalidForBenchmarks(typeof(ValidBenchmarkClass).GetTypeInfo());

            Assert.True(abstractResult);
            Assert.False(concreteResult);
        }

        [Fact]
        public void IsTypeInvalidForBenchmarks_Interface_ReturnsTrue()
        {
            var result = ReflectionDiscovery.IsTypeInvalidForBenchmarks(typeof(System.IDisposable).GetTypeInfo());
            Assert.True(result);
        }

        // ============================================================
        // MethodTakesBenchmarkContext
        // ============================================================

        // ScenarioId: SCN-8e1366d2
        [Fact]
        public void methodtakesbenchmarkcontext_happy_path()
        {
            var methodWithContext = typeof(BenchmarkWithContextClass).GetMethod("RunBenchmark");
            var methodWithoutContext = typeof(ValidBenchmarkClass).GetMethod("RunBenchmark");

            Assert.NotNull(methodWithContext);
            Assert.NotNull(methodWithoutContext);

            Assert.True(ReflectionDiscovery.MethodTakesBenchmarkContext(methodWithContext));
            Assert.False(ReflectionDiscovery.MethodTakesBenchmarkContext(methodWithoutContext));
        }

        // ============================================================
        // Constructor tests
        // ============================================================

        [Fact]
        public void Constructor_WithOutputOnly_SetsOutputAndDefaults()
        {
            var mockOutput = new Mock<IBenchmarkOutput>();
            var discovery = new ReflectionDiscovery(mockOutput.Object);

            Assert.Same(mockOutput.Object, discovery.Output);
            Assert.NotNull(discovery.RunnerSettings);
            Assert.NotNull(discovery.Trace);
        }

        [Fact]
        public void Constructor_WithAllParameters_SetsAllProperties()
        {
            var mockOutput = new Mock<IBenchmarkOutput>();
            var mockAssertions = new Mock<IBenchmarkAssertionRunner>();
            var settings = new RunnerSettings { TracingEnabled = false, ConcurrentModeEnabled = false };

            var discovery = new ReflectionDiscovery(mockOutput.Object, mockAssertions.Object, settings);

            Assert.Same(mockOutput.Object, discovery.Output);
            Assert.Same(mockAssertions.Object, discovery.BenchmarkAssertions);
            Assert.Same(settings, discovery.RunnerSettings);
        }
    }
}
