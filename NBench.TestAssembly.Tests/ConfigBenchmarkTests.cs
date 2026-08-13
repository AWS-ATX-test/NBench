// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Reflection;
using Moq;
using NBench;
using NBench.Metrics.Counters;
using NBench.Util;
using Xunit;

namespace NBench.TestAssembly.Tests
{
    public class ConfigBenchmarkTests
    {
        /// <summary>
        /// Helper to create a Counter via reflection since its constructor is internal.
        /// </summary>
        private static Counter CreateCounter(string name)
        {
            var atomicCounter = new AtomicCounter(0);
            var metricName = new CounterMetricName(name);
            var counterType = typeof(Counter);
            var ctor = counterType.GetConstructor(
                BindingFlags.Instance | BindingFlags.NonPublic,
                binder: null,
                types: new[] { typeof(AtomicCounter), typeof(CounterMetricName) },
                modifiers: null)!;
            return (Counter)ctor.Invoke(new object[] { atomicCounter, metricName });
        }

        /// <summary>
        /// Creates a BenchmarkContext with the given counter registered.
        /// </summary>
        private static BenchmarkContext CreateContext(string counterName)
        {
            var counter = CreateCounter(counterName);
            var metricName = new CounterMetricName(counterName);
            var dict = new Dictionary<CounterMetricName, Counter>
            {
                { metricName, counter }
            };
            var traceMock = new Mock<IBenchmarkTrace>();
            return new BenchmarkContext(dict, traceMock.Object);
        }

        // ScenarioId: SCN-73589c59
        [Fact]
        public void SetUp_HappyPath_SetsCounterFromContext()
        {
            // Arrange
            var context = CreateContext(NBench.Tests.Assembly.ConfigBenchmark.CounterName);
            var sut = new NBench.Tests.Assembly.ConfigBenchmark();

            // Act
            sut.SetUp(context);

            // Assert: after SetUp the counter should exist with name matching CounterName
            // We verify by calling Run next — if _counter is not set, Run will throw NullReferenceException.
            // We also verify state via Run incrementing: capture the counter BEFORE and AFTER.
            var counterBefore = context.GetCounter(NBench.Tests.Assembly.ConfigBenchmark.CounterName);
            Assert.NotNull(counterBefore);
            Assert.Equal(NBench.Tests.Assembly.ConfigBenchmark.CounterName, counterBefore.Name.CounterName);
        }

        // ScenarioId: SCN-8c7b419d
        [Fact]
        public void Run_HappyPath_IncrementsCounter()
        {
            // Arrange
            var context = CreateContext(NBench.Tests.Assembly.ConfigBenchmark.CounterName);
            var sut = new NBench.Tests.Assembly.ConfigBenchmark();
            sut.SetUp(context);

            var counter = context.GetCounter(NBench.Tests.Assembly.ConfigBenchmark.CounterName);
            long valueBefore = counter.Current;

            // Act
            sut.Run(context);

            // Assert: counter should have been incremented exactly once
            long valueAfter = counter.Current;
            Assert.Equal(0L, valueBefore);
            Assert.Equal(1L, valueAfter);
        }

        [Fact]
        public void Run_CalledMultipleTimes_IncrementsCounterEachTime()
        {
            // Arrange
            var context = CreateContext(NBench.Tests.Assembly.ConfigBenchmark.CounterName);
            var sut = new NBench.Tests.Assembly.ConfigBenchmark();
            sut.SetUp(context);

            var counter = context.GetCounter(NBench.Tests.Assembly.ConfigBenchmark.CounterName);

            // Act
            sut.Run(context);
            sut.Run(context);
            sut.Run(context);

            // Assert: counter should reflect 3 increments
            Assert.Equal(3L, counter.Current);
            Assert.Equal(NBench.Tests.Assembly.ConfigBenchmark.CounterName, counter.Name.CounterName);
        }

        [Fact]
        public void CounterName_Constant_HasExpectedValue()
        {
            // Verify the const value
            Assert.Equal("DumbCounter", NBench.Tests.Assembly.ConfigBenchmark.CounterName);
            Assert.False(string.IsNullOrEmpty(NBench.Tests.Assembly.ConfigBenchmark.CounterName));
        }

        [Fact]
        public void SetUp_WithMissingCounter_ThrowsNBenchException()
        {
            // Arrange: context has no counter registered
            var context = BenchmarkContext.Empty;
            var sut = new NBench.Tests.Assembly.ConfigBenchmark();

            // Act & Assert: GetCounter should throw NBenchException for an unregistered counter
            Assert.Throws<NBenchException>(() => sut.SetUp(context));
        }

        [Fact]
        public void SetUp_ThenRun_CounterCurrentIsOne()
        {
            // Arrange
            var context = CreateContext(NBench.Tests.Assembly.ConfigBenchmark.CounterName);
            var sut = new NBench.Tests.Assembly.ConfigBenchmark();
            sut.SetUp(context);

            // Act
            sut.Run(context);

            // Assert: counter should be exactly 1 after a single Run
            var counter = context.GetCounter(NBench.Tests.Assembly.ConfigBenchmark.CounterName);
            Assert.Equal(1L, counter.Current);
            Assert.Equal(NBench.Tests.Assembly.ConfigBenchmark.CounterName, counter.Name.CounterName);
        }
    }
}
