// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Linq;
using NBench.Collection.Timing;
using NBench.Metrics.Timing;
using NBench.Sdk;
using Xunit;

namespace NBench.Tests
{
    public class TimingMeasurementConfiguratorTests
    {
        private readonly TimingMeasurementConfigurator _sut = new TimingMeasurementConfigurator();

        // ScenarioId: SCN-7b68cee6
        [Fact]
        public void getbenchmarksettings_happy_path()
        {
            var attribute = new TimingMeasurementAttribute();

            var result = _sut.GetBenchmarkSettings(attribute).ToList();

            Assert.NotNull(result);
            Assert.Single(result);
            var setting = Assert.IsType<TimingBenchmarkSetting>(result[0]);
            Assert.Equal(Assertion.Empty, setting.Assertion);
        }

        // ScenarioId: SCN-215abc5e
        [Fact]
        public void getbenchmarksettings_if_elapsedtimeassertionattribute_null_true()
        {
            // elapsedTimeAssertionAttribute == null is TRUE when instance is plain TimingMeasurementAttribute
            var attribute = new TimingMeasurementAttribute();

            var result = _sut.GetBenchmarkSettings(attribute).ToList();

            Assert.Single(result);
            var setting = Assert.IsType<TimingBenchmarkSetting>(result[0]);
            // Empty assertion is returned in the true branch
            Assert.Equal(Assertion.Empty, setting.Assertion);
        }

        // ScenarioId: SCN-19393595
        [Fact]
        public void getbenchmarksettings_if_elapsedtimeassertionattribute_null_false()
        {
            // elapsedTimeAssertionAttribute == null is FALSE when instance is ElapsedTimeAssertionAttribute
            var attribute = new ElapsedTimeAssertionAttribute { MaxTimeMilliseconds = 1000 };

            var result = _sut.GetBenchmarkSettings(attribute).ToList();

            Assert.Single(result);
            var setting = Assert.IsType<TimingBenchmarkSetting>(result[0]);
            // Not empty - has actual assertion
            Assert.NotEqual(Assertion.Empty, setting.Assertion);
        }

        // ScenarioId: SCN-92e968ee
        [Fact]
        public void getbenchmarksettings_if_elapsedtimeassertionattribute_mintimemilliseconds_0_true()
        {
            // MinTimeMilliseconds == 0 is TRUE (default value)
            var attribute = new ElapsedTimeAssertionAttribute
            {
                MaxTimeMilliseconds = 1000,
                MinTimeMilliseconds = 0
            };

            var result = _sut.GetBenchmarkSettings(attribute).ToList();

            Assert.Single(result);
            var setting = Assert.IsType<TimingBenchmarkSetting>(result[0]);
            // Should use LessThanOrEqualTo condition when MinTime == 0
            Assert.Equal(MustBe.LessThanOrEqualTo, setting.Assertion.Condition);
            Assert.Equal(1000.0, setting.Assertion.Value);
        }

        // ScenarioId: SCN-2043d4b3
        [Fact]
        public void getbenchmarksettings_if_elapsedtimeassertionattribute_mintimemilliseconds_0_false()
        {
            // MinTimeMilliseconds == 0 is FALSE when MinTimeMilliseconds is set to non-zero
            var attribute = new ElapsedTimeAssertionAttribute
            {
                MaxTimeMilliseconds = 1000,
                MinTimeMilliseconds = 100
            };

            var result = _sut.GetBenchmarkSettings(attribute).ToList();

            Assert.Single(result);
            var setting = Assert.IsType<TimingBenchmarkSetting>(result[0]);
            // Should use Between condition when MinTime != 0
            Assert.Equal(MustBe.Between, setting.Assertion.Condition);
            Assert.Equal(100.0, setting.Assertion.Value);
            Assert.Equal(1000.0, setting.Assertion.MaxValue);
        }

        // ScenarioId: SCN-2b9087f0
        [Fact]
        public void getname_happy_path()
        {
            var attribute = new TimingMeasurementAttribute();

            var result = _sut.GetName(attribute);

            Assert.NotNull(result);
            Assert.IsType<TimingMetricName>(result);
            Assert.Equal(TimingMetricName.Default, result);
        }

        // ScenarioId: SCN-afafa248
        [Fact]
        public void getmetricsprovider_happy_path()
        {
            var attribute = new TimingMeasurementAttribute();

            var result = _sut.GetMetricsProvider(attribute);

            Assert.NotNull(result);
            Assert.IsType<TimingSelector>(result);
            Assert.Same(TimingMeasurementConfigurator.Selector, result);
        }

        [Fact]
        public void GetBenchmarkSettings_ElapsedTimeAssertion_WithMaxOnly_UsesLessThanOrEqualTo()
        {
            var attribute = new ElapsedTimeAssertionAttribute { MaxTimeMilliseconds = 500 };

            var result = _sut.GetBenchmarkSettings(attribute).ToList();

            Assert.Single(result);
            var setting = Assert.IsType<TimingBenchmarkSetting>(result[0]);
            Assert.Equal(MustBe.LessThanOrEqualTo, setting.Assertion.Condition);
            Assert.Null(setting.Assertion.MaxValue);
        }

        [Fact]
        public void GetName_ReturnsDefaultTimingMetricName()
        {
            var attribute = new ElapsedTimeAssertionAttribute { MaxTimeMilliseconds = 1000 };

            var result = _sut.GetName(attribute);

            Assert.Equal(TimingMetricName.Default, result);
            Assert.Equal(TimingMetricName.DefaultName, result.ToString());
        }
    }
}
