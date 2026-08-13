// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using NBench.Metrics.Counters;
using NBench.Util;
using Xunit;

namespace NBench.Tests
{
    public class CounterTests
    {
        private Counter CreateCounter(long seed = 0, string name = "TestCounter")
        {
            var atomicCounter = new AtomicCounter(seed);
            var metricName = new CounterMetricName(name);
            return BenchmarkContextHelper.CreateCounter(atomicCounter, metricName);
        }

        // ScenarioId: SCN-aa1d56d6
        [Fact]
        public void increment_happy_path()
        {
            var counter = CreateCounter(seed: 0);

            counter.Increment();

            Assert.Equal(1L, counter.Current);
            Assert.Equal(new CounterMetricName("TestCounter"), counter.Name);
        }

        // ScenarioId: SCN-19bee156
        [Fact]
        public void increment_long_happy_path()
        {
            var counter = CreateCounter(seed: 0);

            counter.Increment(10L);

            Assert.Equal(10L, counter.Current);
            Assert.NotNull(counter.Name);
        }

        // ScenarioId: SCN-749085ef
        [Fact]
        public void decrement_happy_path()
        {
            var counter = CreateCounter(seed: 5);

            counter.Decrement();

            Assert.Equal(4L, counter.Current);
            Assert.Equal(new CounterMetricName("TestCounter"), counter.Name);
        }

        // ScenarioId: SCN-38b88103
        [Fact]
        public void decrement_long_happy_path()
        {
            var counter = CreateCounter(seed: 20);

            counter.Decrement(5L);

            Assert.Equal(15L, counter.Current);
            Assert.NotNull(counter.Name);
        }

        [Fact]
        public void Increment_MultipleTimesAccumulatesCorrectly()
        {
            var counter = CreateCounter(seed: 0);

            counter.Increment();
            counter.Increment();
            counter.Increment(5);

            Assert.Equal(7L, counter.Current);
            Assert.NotNull(counter.Name);
        }

        [Fact]
        public void Decrement_MultipleTimesAccumulatesCorrectly()
        {
            var counter = CreateCounter(seed: 100);

            counter.Decrement();
            counter.Decrement(10);

            Assert.Equal(89L, counter.Current);
            Assert.NotNull(counter.Name);
        }

        [Fact]
        public void Current_ReflectsInitialSeed()
        {
            var counter = CreateCounter(seed: 42);

            Assert.Equal(42L, counter.Current);
            Assert.Equal("TestCounter", counter.Name.CounterName);
        }

        [Fact]
        public void Name_MatchesConstructorArgument()
        {
            var counter = CreateCounter(seed: 0, name: "SpecialCounter");

            Assert.Equal("SpecialCounter", counter.Name.CounterName);
            Assert.Equal(0L, counter.Current);
        }

        [Fact]
        public void Increment_ThenDecrement_ReturnsToOriginal()
        {
            var counter = CreateCounter(seed: 50);

            counter.Increment(25);
            counter.Decrement(25);

            Assert.Equal(50L, counter.Current);
            Assert.NotNull(counter.Name);
        }

        [Fact]
        public void Decrement_BelowZero_AllowsNegativeValues()
        {
            var counter = CreateCounter(seed: 0);

            counter.Decrement(5);

            Assert.Equal(-5L, counter.Current);
            Assert.NotNull(counter.Name);
        }
    }
}
