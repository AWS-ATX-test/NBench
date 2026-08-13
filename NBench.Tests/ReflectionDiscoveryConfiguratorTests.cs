using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Moq;
using NBench;
using NBench.Metrics.Counters;
using NBench.Metrics.GarbageCollection;
using NBench.Reporting;
using NBench.Sdk;
using NBench.Sdk.Compiler;
using NBench.Sdk.Compiler.Assemblies;
using Xunit;

namespace NBench.Tests
{
    public class ReflectionDiscoveryConfiguratorTests
    {
        private readonly Mock<IBenchmarkOutput> _outputMock;
        private readonly ReflectionDiscovery _discovery;

        public ReflectionDiscoveryConfiguratorTests()
        {
            _outputMock = new Mock<IBenchmarkOutput>();
            _discovery = new ReflectionDiscovery(_outputMock.Object);
        }

        // ============================================================
        // GetConfiguratorForMeasurement tests
        // ============================================================

        [Fact]
        public void get_configurator_for_measurement_returns_empty_configurator_when_no_match_found()
        {
            // Use an IAssemblyLoader that returns an assembly with no configurators
            var loaderMock = new Mock<IAssemblyLoader>();
            loaderMock.Setup(x => x.AssemblyAndDependencies)
                .Returns(new[] { typeof(string).Assembly }); // mscorlib - no configurators
            loaderMock.Setup(x => x.Assembly).Returns(typeof(string).Assembly);

            var result = _discovery.GetConfiguratorForMeasurement(typeof(UnknownMeasurementAttribute), loaderMock.Object);

            Assert.Same(MeasurementConfigurator.EmptyConfigurator.Instance, result);
            Assert.IsType<MeasurementConfigurator.EmptyConfigurator>(result);
        }

        [Fact]
        public void get_configurator_for_measurement_returns_real_instance_when_match_found()
        {
            var loaderMock = new Mock<IAssemblyLoader>();
            loaderMock.Setup(x => x.AssemblyAndDependencies)
                .Returns(new[] { typeof(GcMeasurementConfigurator).Assembly });
            loaderMock.Setup(x => x.Assembly).Returns(typeof(GcMeasurementConfigurator).Assembly);

            var result = _discovery.GetConfiguratorForMeasurement(typeof(GcMeasurementAttribute), loaderMock.Object);

            Assert.NotSame(MeasurementConfigurator.EmptyConfigurator.Instance, result);
            Assert.IsType<GcMeasurementConfigurator>(result);
        }

        // ScenarioId: SCN-3099503f
        [Fact]
        public void getconfiguratorformeasurement_happy_path()
        {
            var loaderMock = new Mock<IAssemblyLoader>();
            loaderMock.Setup(x => x.AssemblyAndDependencies)
                .Returns(new[] { typeof(GcMeasurementConfigurator).Assembly });
            loaderMock.Setup(x => x.Assembly).Returns(typeof(GcMeasurementConfigurator).Assembly);

            var result = _discovery.GetConfiguratorForMeasurement(typeof(GcMeasurementAttribute), loaderMock.Object);

            Assert.NotNull(result);
            Assert.IsType<GcMeasurementConfigurator>(result);
        }

        // ============================================================
        // FindBestMatchingConfiguratorForMeasurement tests
        // ============================================================

        [Fact]
        public void find_best_matching_configurator_includes_type_when_supportsType_is_true()
        {
            var configurators = new[] { typeof(GcMeasurementConfigurator) };
            var result = ReflectionDiscovery.FindBestMatchingConfiguratorForMeasurement(
                typeof(GcMeasurementAttribute), configurators);

            Assert.NotEqual(MeasurementConfigurator.EmptyConfiguratorType, result);
            Assert.Equal(typeof(GcMeasurementConfigurator), result);
        }

        [Fact]
        public void find_best_matching_configurator_excludes_type_when_supportsType_is_false()
        {
            // OtherMeasurementConfigurator targets OtherMeasurementAttr, not UnknownMeasurementAttribute
            var configurators = new[] { typeof(OtherMeasurementConfigurator) };
            var result = ReflectionDiscovery.FindBestMatchingConfiguratorForMeasurement(
                typeof(UnknownMeasurementAttribute), configurators);

            Assert.Equal(MeasurementConfigurator.EmptyConfiguratorType, result);
        }

        [Fact]
        public void find_best_matching_configurator_returns_empty_type_when_no_configurators_support_measurement()
        {
            var result = ReflectionDiscovery.FindBestMatchingConfiguratorForMeasurement(
                typeof(GcMeasurementAttribute), Enumerable.Empty<Type>());

            Assert.Equal(MeasurementConfigurator.EmptyConfiguratorType, result);
        }

        [Fact]
        public void find_best_matching_configurator_proceeds_to_traversal_when_candidates_exist()
        {
            var configurators = new[] { typeof(UnknownMeasurementConfigurator) };
            var result = ReflectionDiscovery.FindBestMatchingConfiguratorForMeasurement(
                typeof(UnknownMeasurementAttribute), configurators);

            Assert.NotEqual(MeasurementConfigurator.EmptyConfiguratorType, result);
            Assert.Equal(typeof(UnknownMeasurementConfigurator), result);
        }

        [Fact]
        public void find_best_matching_configurator_traverses_base_class_chain_until_object()
        {
            // DerivedMeasurementAttr extends BaseMeasurementAttr
            // BaseMeasurementConfigurator targets BaseMeasurementAttr
            // So DerivedMeasurementAttr should match via base class traversal
            var configurators = new[] { typeof(BaseMeasurementConfigurator) };
            var result = ReflectionDiscovery.FindBestMatchingConfiguratorForMeasurement(
                typeof(DerivedMeasurementAttr), configurators);

            Assert.NotEqual(MeasurementConfigurator.EmptyConfiguratorType, result);
            Assert.Equal(typeof(BaseMeasurementConfigurator), result);
        }

        [Fact]
        public void find_best_matching_configurator_while_loop_exits_when_current_type_is_object()
        {
            // OtherMeasurementConfigurator does not support UnknownMeasurementAttribute
            var configurators = new[] { typeof(OtherMeasurementConfigurator) };
            var result = ReflectionDiscovery.FindBestMatchingConfiguratorForMeasurement(
                typeof(UnknownMeasurementAttribute), configurators);

            Assert.Equal(MeasurementConfigurator.EmptyConfiguratorType, result);
        }

        [Fact]
        public void find_best_matching_configurator_exact_base_class_match_returns_configurator()
        {
            var configurators = new[] { typeof(GcMeasurementConfigurator) };
            var result = ReflectionDiscovery.FindBestMatchingConfiguratorForMeasurement(
                typeof(GcMeasurementAttribute), configurators);

            Assert.Equal(typeof(GcMeasurementConfigurator), result);
        }

        [Fact]
        public void find_best_matching_configurator_no_exact_base_class_match_continues_traversal()
        {
            // DerivedMeasurementAttr -> BaseMeasurementAttr: only BaseMeasurementConfigurator matches at base level
            var configurators = new[] { typeof(BaseMeasurementConfigurator) };
            var result = ReflectionDiscovery.FindBestMatchingConfiguratorForMeasurement(
                typeof(DerivedMeasurementAttr), configurators);

            Assert.Equal(typeof(BaseMeasurementConfigurator), result);
            Assert.NotEqual(MeasurementConfigurator.EmptyConfiguratorType, result);
        }

        [Fact]
        public void find_best_matching_configurator_interface_match_returns_configurator()
        {
            // Direct configurator match
            var configurators = new[] { typeof(UnknownMeasurementConfigurator) };
            var result = ReflectionDiscovery.FindBestMatchingConfiguratorForMeasurement(
                typeof(UnknownMeasurementAttribute), configurators);

            Assert.Equal(typeof(UnknownMeasurementConfigurator), result);
            Assert.NotEqual(MeasurementConfigurator.EmptyConfiguratorType, result);
        }

        [Fact]
        public void find_best_matching_configurator_dependency_failure_with_null_configurators()
        {
            Assert.ThrowsAny<Exception>(() =>
                ReflectionDiscovery.FindBestMatchingConfiguratorForMeasurement(
                    typeof(GcMeasurementAttribute), null));
        }

        // ScenarioId: SCN-2880bf1e
        [Fact]
        public void findbestmatchingconfiguratorformeasurement_happy_path()
        {
            var configurators = new[] { typeof(GcMeasurementConfigurator) };
            var result = ReflectionDiscovery.FindBestMatchingConfiguratorForMeasurement(
                typeof(GcMeasurementAttribute), configurators);

            Assert.NotNull(result);
            Assert.Equal(typeof(GcMeasurementConfigurator), result);
        }

        // ============================================================
        // ConfiguratorSupportsMeasurement tests
        // ============================================================

        [Fact]
        public void configurator_supports_measurement_traversal_exits_when_reaching_object()
        {
            // OtherMeasurementConfigurator targets OtherMeasurementAttr - should return true for exact match
            var matchResult = ReflectionDiscovery.ConfiguratorSupportsMeasurement(
                typeof(OtherMeasurementAttr), typeof(OtherMeasurementConfigurator), exact: true);
            Assert.True(matchResult);

            // For a completely different measurement type, should return false
            var noMatchResult = ReflectionDiscovery.ConfiguratorSupportsMeasurement(
                typeof(UnknownMeasurementAttribute), typeof(OtherMeasurementConfigurator), exact: true);
            Assert.False(noMatchResult);
        }

        [Fact]
        public void configurator_supports_measurement_skips_type_without_configurator_interfaces_and_descends()
        {
            // BaseMeasurementConfigurator extends MeasurementConfigurator<BaseMeasurementAttr>
            // Test: exact match for BaseMeasurementAttr
            var result = ReflectionDiscovery.ConfiguratorSupportsMeasurement(
                typeof(BaseMeasurementAttr), typeof(BaseMeasurementConfigurator), exact: true);
            Assert.True(result);
        }

        [Fact]
        public void configurator_supports_measurement_returns_true_when_configurator_has_direct_interface_match()
        {
            var result = ReflectionDiscovery.ConfiguratorSupportsMeasurement(
                typeof(GcMeasurementAttribute), typeof(GcMeasurementConfigurator), exact: true);
            Assert.True(result);
        }

        // ScenarioId: SCN-b78dd6a5
        [Fact]
        public void configuratorsupportsmeasurement_happy_path()
        {
            var result = ReflectionDiscovery.ConfiguratorSupportsMeasurement(
                typeof(GcMeasurementAttribute), typeof(GcMeasurementConfigurator), exact: false);
            Assert.True(result);
        }

        [Fact]
        public void ConfiguratorSupportsMeasurement_NonExact_AssignableType_ReturnsTrue()
        {
            // Non-exact: DerivedMeasurementAttr is assignable from BaseMeasurementAttr
            var result = ReflectionDiscovery.ConfiguratorSupportsMeasurement(
                typeof(DerivedMeasurementAttr), typeof(BaseMeasurementConfigurator), exact: false);
            Assert.True(result);
        }

        // ============================================================
        // GetConfiguratorTypeForMeasurement tests
        // ============================================================

        // ScenarioId: SCN-ac4c4776
        [Fact]
        public void getconfiguratortypeformeasurement_happy_path()
        {
            var loaderMock = new Mock<IAssemblyLoader>();
            loaderMock.Setup(x => x.AssemblyAndDependencies)
                .Returns(new[] { typeof(GcMeasurementConfigurator).Assembly });
            loaderMock.Setup(x => x.Assembly).Returns(typeof(GcMeasurementConfigurator).Assembly);

            var result = _discovery.GetConfiguratorTypeForMeasurement(typeof(GcMeasurementAttribute), loaderMock.Object);

            Assert.NotNull(result);
            Assert.Equal(typeof(GcMeasurementConfigurator), result);
        }

        [Fact]
        public void GetConfiguratorTypeForMeasurement_CachesResult()
        {
            var loaderMock = new Mock<IAssemblyLoader>();
            loaderMock.Setup(x => x.AssemblyAndDependencies)
                .Returns(new[] { typeof(GcMeasurementConfigurator).Assembly });
            loaderMock.Setup(x => x.Assembly).Returns(typeof(GcMeasurementConfigurator).Assembly);

            var result1 = _discovery.GetConfiguratorTypeForMeasurement(typeof(GcMeasurementAttribute), loaderMock.Object);
            var result2 = _discovery.GetConfiguratorTypeForMeasurement(typeof(GcMeasurementAttribute), loaderMock.Object);

            Assert.Equal(result1, result2);
            // Both should be the same type
            Assert.Equal(typeof(GcMeasurementConfigurator), result1);
        }

        // ============================================================
        // LoadAllTypeConfigurators tests
        // ============================================================

        // ScenarioId: SCN-4cf88cb4
        [Fact]
        public void loadalltypeconfigurators_happy_path()
        {
            var loaderMock = new Mock<IAssemblyLoader>();
            loaderMock.Setup(x => x.AssemblyAndDependencies)
                .Returns(new[] { typeof(GcMeasurementConfigurator).Assembly });

            var result = ReflectionDiscovery.LoadAllTypeConfigurators(loaderMock.Object).ToList();

            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Contains(typeof(GcMeasurementConfigurator), result);
        }

        [Fact]
        public void LoadAllTypeConfigurators_EmptyAssembly_ReturnsNoConfigurators()
        {
            var loaderMock = new Mock<IAssemblyLoader>();
            loaderMock.Setup(x => x.AssemblyAndDependencies)
                .Returns(new[] { typeof(string).Assembly });

            var result = ReflectionDiscovery.LoadAllTypeConfigurators(loaderMock.Object).ToList();

            Assert.NotNull(result);
            // mscorlib should have no IMeasurementConfigurator<T> types
            Assert.Empty(result);
        }

        // ============================================================
        // IsValidConfiguratorType tests
        // ============================================================

        // ScenarioId: SCN-d7a76096
        [Fact]
        public void isvalidconfiguratortype_happy_path()
        {
            var isValid = ReflectionDiscovery.IsValidConfiguratorType(typeof(GcMeasurementConfigurator));
            Assert.True(isValid);

            var isNotValid = ReflectionDiscovery.IsValidConfiguratorType(typeof(string));
            Assert.False(isNotValid);
        }

        [Fact]
        public void IsValidConfiguratorType_CustomConfigurator_ReturnsTrue()
        {
            var result = ReflectionDiscovery.IsValidConfiguratorType(typeof(UnknownMeasurementConfigurator));
            Assert.True(result);
        }

        [Fact]
        public void IsValidConfiguratorType_EmptyConfiguratorType_ReturnsFalse()
        {
            // The EmptyConfiguratorType does NOT implement IMeasurementConfigurator<T>
            // so IsValidConfiguratorType should return false for it
            var result = ReflectionDiscovery.IsValidConfiguratorType(typeof(MeasurementConfigurator.EmptyConfigurator));
            Assert.False(result);
        }
    }
}
