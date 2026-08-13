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
    public class CounterThroughputBenchmarkTests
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
            // Counter has an internal constructor; we must use reflection or rely on
            // BenchmarkContext.Empty, which ships its own counter bag.
            // Since Counter's ctor is internal we build the context via its public
            // dictionary-based constructor and pass the counter we own.
            //
            // BenchmarkContext accepts IReadOnlyDictionary<CounterMetricName, Counter>,
            // but Counter's ctor is internal — we cannot new Counter(...) from tests.
            //
            // Work-around: use BenchmarkContext.Empty and add a counter via the
            // public constructor + a dictionary containing a Counter obtained from an
            // existing BenchmarkContext (GetCounter) after pre-populating it.
            //
            // Because Counter's constructor is internal, the only supported path is to
            // rely on BenchmarkContext.Empty.GetCounter which throws for unknown names,
            // OR to create a context via the public ctor with a Counter we obtained
            // some other way.
            //
            // The cleanest supported approach: create a *real* AtomicCounter, build the
            // Counter via internal ctor using reflection, then wrap in BenchmarkContext.
            var counterType = typeof(Counter);
            var ctor = counterType.GetConstructors(
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)[0];
            var counter = (Counter)ctor.Invoke(new object[] { atomic, metricName });

            var dict = new Dictionary<CounterMetricName, Counter> { { metricName, counter } };
            var traceMock = new Mock<IBenchmarkTrace>();
            var ctx = new BenchmarkContext(dict, traceMock.Object);
            return (ctx, atomic);
        }

        // ScenarioId: SCN-8851277b
        [Fact]
        public void SetUp_WithValidContext_SetsCounterField()
        {
            var (context, atomic) = CreateContext(CounterThroughputBenchmark.CounterName);
            var sut = new CounterThroughputBenchmark();

            // SetUp should not throw and should store the counter internally
            sut.SetUp(context);

            // Verify the counter is retrievable from the context (not just null)
            var counter = context.GetCounter(CounterThroughputBenchmark.CounterName);
            Assert.NotNull(counter);
            Assert.Equal(CounterThroughputBenchmark.CounterName, counter.Name.CounterName);
        }

        // ScenarioId: SCN-44cd742b
        [Fact]
        public void Run_AfterSetUp_IncrementsCounter()
        {
            var (context, atomic) = CreateContext(CounterThroughputBenchmark.CounterName);
            var sut = new CounterThroughputBenchmark();
            sut.SetUp(context);

            // Record the count before Run
            long before = atomic.Current;

            sut.Run();

            long after = atomic.Current;
            Assert.Equal(before + 1L, after);
            Assert.Equal(1L, after);
        }

        [Fact]
        public void Run_CalledMultipleTimes_IncrementsCounterEachTime()
        {
            var (context, atomic) = CreateContext(CounterThroughputBenchmark.CounterName);
            var sut = new CounterThroughputBenchmark();
            sut.SetUp(context);

            sut.Run();
            sut.Run();
            sut.Run();

            Assert.Equal(3L, atomic.Current);
            Assert.Equal(3L, context.GetCounter(CounterThroughputBenchmark.CounterName).Current);
        }

        [Fact]
        public void CounterName_HasExpectedValue()
        {
            Assert.Equal("ThroughputBenchmark", CounterThroughputBenchmark.CounterName);
            Assert.False(string.IsNullOrEmpty(CounterThroughputBenchmark.CounterName));
        }
    }
}
