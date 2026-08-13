// Shared test fixture types for ReflectionDiscovery tests
// These types are used across multiple test files in this batch

using System;
using System.Collections.Generic;
using System.Linq;
using NBench;
using NBench.Collection;
using NBench.Metrics;
using NBench.Sdk;

namespace NBench.Tests
{
    // ===== Measurement Attributes =====

    /// <summary>
    /// A custom MeasurementAttribute with NO registered configurator in common NBench assemblies
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class UnknownMeasurementAttribute : MeasurementAttribute { }

    /// <summary>
    /// Base measurement - used for hierarchy tests
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class BaseMeasurementAttr : MeasurementAttribute { }

    /// <summary>
    /// Derived measurement extending BaseMeasurementAttr
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class DerivedMeasurementAttr : BaseMeasurementAttr { }

    /// <summary>
    /// Unrelated type for testing non-matching configurators
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class OtherMeasurementAttr : MeasurementAttribute { }

    /// <summary>
    /// Interface implemented by a measurement attribute to test interface path
    /// </summary>
    public interface IMyMeasurementInterface { }

    /// <summary>
    /// MeasurementAttribute that implements IMyMeasurementInterface
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class InterfaceMeasurementAttr : MeasurementAttribute, IMyMeasurementInterface { }

    // ===== Measurement Configurators =====

    /// <summary>
    /// Configurator for UnknownMeasurementAttribute
    /// </summary>
    public class UnknownMeasurementConfigurator : MeasurementConfigurator<UnknownMeasurementAttribute>
    {
        public override MetricName GetName(UnknownMeasurementAttribute instance) => null;
        public override MetricsCollectorSelector GetMetricsProvider(UnknownMeasurementAttribute instance) => null;
        public override IEnumerable<IBenchmarkSetting> GetBenchmarkSettings(UnknownMeasurementAttribute instance)
            => Enumerable.Empty<IBenchmarkSetting>();
    }

    /// <summary>
    /// Configurator for BaseMeasurementAttr
    /// </summary>
    public class BaseMeasurementConfigurator : MeasurementConfigurator<BaseMeasurementAttr>
    {
        public override MetricName GetName(BaseMeasurementAttr instance) => null;
        public override MetricsCollectorSelector GetMetricsProvider(BaseMeasurementAttr instance) => null;
        public override IEnumerable<IBenchmarkSetting> GetBenchmarkSettings(BaseMeasurementAttr instance)
            => Enumerable.Empty<IBenchmarkSetting>();
    }

    /// <summary>
    /// Configurator for OtherMeasurementAttr (targets a different measurement type)
    /// </summary>
    public class OtherMeasurementConfigurator : MeasurementConfigurator<OtherMeasurementAttr>
    {
        public override MetricName GetName(OtherMeasurementAttr instance) => null;
        public override MetricsCollectorSelector GetMetricsProvider(OtherMeasurementAttr instance) => null;
        public override IEnumerable<IBenchmarkSetting> GetBenchmarkSettings(OtherMeasurementAttr instance)
            => Enumerable.Empty<IBenchmarkSetting>();
    }

    // ===== Benchmark Classes (used by ReflectionDiscovery and TestRunner tests) =====

    /// <summary>
    /// Valid benchmark class with GcMeasurement
    /// </summary>
    public class ValidBenchmarkClass
    {
        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, TestMode = TestMode.Test)]
        [GcMeasurement(GcMetric.TotalCollections, GcGeneration.Gen0)]
        public void RunBenchmark() { }
    }

    /// <summary>
    /// Valid benchmark class with setup and cleanup
    /// </summary>
    public class BenchmarkWithSetupAndCleanup
    {
        [PerfSetup]
        public void Setup() { }

        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, TestMode = TestMode.Test)]
        [GcMeasurement(GcMetric.TotalCollections, GcGeneration.Gen0)]
        public void RunBenchmark() { }

        [PerfCleanup]
        public void Cleanup() { }
    }

    /// <summary>
    /// Class with multiple setup methods (invalid - should throw)
    /// </summary>
    public class BenchmarkWithMultipleSetups
    {
        [PerfSetup]
        public void Setup1() { }

        [PerfSetup]
        public void Setup2() { }

        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, TestMode = TestMode.Test)]
        [GcMeasurement(GcMetric.TotalCollections, GcGeneration.Gen0)]
        public void RunBenchmark() { }
    }

    /// <summary>
    /// Class with multiple cleanup methods (invalid - should throw)
    /// </summary>
    public class BenchmarkWithMultipleCleanups
    {
        [PerfCleanup]
        public void Cleanup1() { }

        [PerfCleanup]
        public void Cleanup2() { }

        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, TestMode = TestMode.Test)]
        [GcMeasurement(GcMetric.TotalCollections, GcGeneration.Gen0)]
        public void RunBenchmark() { }
    }

    /// <summary>
    /// Abstract benchmark class (invalid for benchmarks)
    /// </summary>
    public abstract class AbstractBenchmarkClass
    {
        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, TestMode = TestMode.Test)]
        [GcMeasurement(GcMetric.TotalCollections, GcGeneration.Gen0)]
        public abstract void RunBenchmark();
    }

    /// <summary>
    /// Benchmark class with a custom measurement attribute (UnknownMeasurementAttribute)
    /// NOTE: UnknownMeasurementConfigurator IS defined in this assembly, so the discovery will find it.
    /// Used for testing cases where the measurement type's assembly is searched.
    /// </summary>
    public class UnknownMeasurementBenchmarkClass
    {
        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, TestMode = TestMode.Test)]
        [UnknownMeasurement]
        public void RunBenchmark() { }
    }

    /// <summary>
    /// Benchmark class with a method that takes BenchmarkContext
    /// </summary>
    public class BenchmarkWithContextClass
    {
        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, TestMode = TestMode.Test)]
        [GcMeasurement(GcMetric.TotalCollections, GcGeneration.Gen0)]
        public void RunBenchmark(BenchmarkContext context) { }
    }

    /// <summary>
    /// Benchmark class with NO setup method
    /// </summary>
    public class BenchmarkWithNoSetup
    {
        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, TestMode = TestMode.Test)]
        [GcMeasurement(GcMetric.TotalCollections, GcGeneration.Gen0)]
        public void RunBenchmark() { }
    }

    /// <summary>
    /// Abstract class WITH a setup attribute (invalid for benchmarks)
    /// </summary>
    public abstract class AbstractClassWithSetup
    {
        [PerfSetup]
        public void Setup() { }
    }

    /// <summary>
    /// Abstract class WITH a cleanup attribute
    /// </summary>
    public abstract class AbstractClassWithCleanup
    {
        [PerfCleanup]
        public void Cleanup() { }
    }

    /// <summary>
    /// A simple benchmark class used for TestRunner integration tests
    /// </summary>
    public class SampleBenchmarkForTestRunner
    {
        [PerfBenchmark(NumberOfIterations = 1, RunMode = RunMode.Iterations, TestMode = TestMode.Test)]
        [GcMeasurement(GcMetric.TotalCollections, GcGeneration.Gen0)]
        public void BasicBenchmark() { }
    }
}
