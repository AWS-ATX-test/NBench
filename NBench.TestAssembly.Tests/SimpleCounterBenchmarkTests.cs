// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using Moq;
using NBench;
using NBench.Metrics.Counters;
using NBench.Util;
using NBench.Tests.Assembly;
using Xunit;

namespace NBench.TestAssembly.Tests
{
    public class SimpleCounterBenchmarkTests
    {
        /// <summary>
        /// Helper: creates a BenchmarkContext pre-loaded with the given counter name.
        /// Returns both the context and the AtomicCounter backing the Counter so we
        /// can inspect its value after calls.
        /// </summary>
        private static (BenchmarkContext context, AtomicCounter atomic) CreateContext(string counterName)
        {
            var atomic = new AtomicCounter(0L);
            var metricName = new CounterMetricName(counterName);

            // Counter's ctor is internal — use reflection to create an instance.
            var counterType = typeof(Counter);
            var ctor = counterType.GetConstructors(
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)[0];
            var counter = (Counter)ctor.Invoke(new object[] { atomic, metricName });

            var dict = new Dictionary<CounterMetricName, Counter> { { metricName, counter } };
            var traceMock = new Mock<IBenchmarkTrace>();
            var ctx = new BenchmarkContext(dict, traceMock.Object);
            return (ctx, atomic);
        }

        // ScenarioId: SCN-3951a925
        [Fact]
        public void SetUp_WithValidContext_SetsCounterField()
        {
            var (context, atomic) = CreateContext(SimpleCounterBenchmark.CounterName);
            var sut = new SimpleCounterBenchmark();

            // SetUp should not throw and should store the counter internally
            sut.SetUp(context);

            // Verify the counter is retrievable from the context (not just null)
            var counter = context.GetCounter(SimpleCounterBenchmark.CounterName);
            Assert.NotNull(counter);
            Assert.Equal(SimpleCounterBenchmark.CounterName, counter.Name.CounterName);
        }

        // ScenarioId: SCN-ddf62b88
        [Fact]
        public void Run_AfterSetUp_IncrementsCounter()
        {
            var (context, atomic) = CreateContext(SimpleCounterBenchmark.CounterName);
            var sut = new SimpleCounterBenchmark();
            sut.SetUp(context);

            // Record the count before Run
            long before = atomic.Current;

            sut.Run(context);

            long after = atomic.Current;
            Assert.Equal(before + 1L, after);
            Assert.Equal(1L, after);
        }

        [Fact]
        public void Run_CalledMultipleTimes_IncrementsCounterEachTime()
        {
            var (context, atomic) = CreateContext(SimpleCounterBenchmark.CounterName);
            var sut = new SimpleCounterBenchmark();
            sut.SetUp(context);

            sut.Run(context);
            sut.Run(context);
            sut.Run(context);

            Assert.Equal(3L, atomic.Current);
            Assert.Equal(3L, context.GetCounter(SimpleCounterBenchmark.CounterName).Current);
        }

        [Fact]
        public void CounterName_HasExpectedValue()
        {
            Assert.Equal("DumbCounter", SimpleCounterBenchmark.CounterName);
            Assert.False(string.IsNullOrEmpty(SimpleCounterBenchmark.CounterName));
        }
    }
}
