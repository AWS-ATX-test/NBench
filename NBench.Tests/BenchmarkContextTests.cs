// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System.Collections.Generic;
using Moq;
using NBench.Metrics.Counters;
using NBench.Tracing;
using NBench.Util;
using Xunit;

namespace NBench.Tests
{
    public class BenchmarkContextTests
    {
        private readonly Mock<IBenchmarkTrace> _traceMock = new Mock<IBenchmarkTrace>();

        private BenchmarkContext CreateContext(Dictionary<CounterMetricName, Counter> counters = null)
        {
            counters = counters ?? new Dictionary<CounterMetricName, Counter>();
            return new BenchmarkContext(counters, _traceMock.Object);
        }

        private Counter CreateCounter(string name = "TestCounter", long seed = 0)
        {
            var atomicCounter = new AtomicCounter(seed);
            var metricName = new CounterMetricName(name);
            // Counter has internal constructor - we must use reflection or access via BenchmarkContext
            // Actually, the Counter constructor is internal - let's create it via the test project
            // We'll build a BenchmarkContext with pre-built counters
            return null; // Will be built inline
        }

        // ScenarioId: SCN-b4ba6baa
        [Fact]
        public void getcounter_happy_path()
        {
            var atomicCounter = new AtomicCounter(0);
            var metricName = new CounterMetricName("myCounter");
            var counter = BenchmarkContextHelper.CreateCounter(atomicCounter, metricName);
            var counters = new Dictionary<CounterMetricName, Counter>
            {
                { metricName, counter }
            };
            var context = new BenchmarkContext(counters, _traceMock.Object);

            var result = context.GetCounter("myCounter");

            Assert.NotNull(result);
            Assert.Equal(metricName, result.Name);
        }

        // ScenarioId: SCN-c730f705 / SCN-ff8a3149
        [Fact]
        public void getcounter_handles_catch_exception_ex()
        {
            var context = CreateContext(); // no counters

            var ex = Assert.Throws<NBenchException>(() => context.GetCounter("nonExistent"));

            Assert.NotNull(ex);
            Assert.Equal("error while retrieving counter", ex.Message);
            Assert.NotNull(ex.InnerException);
        }

        // ScenarioId: SCN-ff8a3149
        [Fact]
        public void getcounter_throw_new_nbenchexception_error_while_retrieving_counter_ex()
        {
            var context = CreateContext();

            var ex = Assert.Throws<NBenchException>(() => context.GetCounter("missingKey"));

            Assert.Equal("error while retrieving counter", ex.Message);
            Assert.IsType<NBenchException>(ex);
        }

        // ScenarioId: SCN-2c47ee42 (try succeeds)
        [Fact]
        public void getcounter_try_true()
        {
            var atomicCounter = new AtomicCounter(5);
            var metricName = new CounterMetricName("successCounter");
            var counter = BenchmarkContextHelper.CreateCounter(atomicCounter, metricName);
            var counters = new Dictionary<CounterMetricName, Counter>
            {
                { metricName, counter }
            };
            var context = new BenchmarkContext(counters, _traceMock.Object);

            var result = context.GetCounter("successCounter");

            Assert.NotNull(result);
            Assert.Equal(5L, result.Current);
        }

        // ScenarioId: SCN-f8ff8e51 (try fails - exception thrown)
        [Fact]
        public void getcounter_try_false()
        {
            var context = CreateContext(); // empty counters - key won't be found

            Assert.Throws<NBenchException>(() => context.GetCounter("doesNotExist"));
        }

        // ScenarioId: SCN-7d841b70
        [Fact]
        public void counterexists_happy_path()
        {
            var atomicCounter = new AtomicCounter(0);
            var metricName = new CounterMetricName("existingCounter");
            var counter = BenchmarkContextHelper.CreateCounter(atomicCounter, metricName);
            var counters = new Dictionary<CounterMetricName, Counter>
            {
                { metricName, counter }
            };
            var context = new BenchmarkContext(counters, _traceMock.Object);

            bool exists = context.CounterExists("existingCounter");
            bool notExists = context.CounterExists("nonExistingCounter");

            Assert.True(exists);
            Assert.False(notExists);
        }

        [Fact]
        public void CounterNames_ReturnsAllRegisteredCounterNames()
        {
            var atomicCounter1 = new AtomicCounter(0);
            var atomicCounter2 = new AtomicCounter(0);
            var metricName1 = new CounterMetricName("counter1");
            var metricName2 = new CounterMetricName("counter2");
            var counter1 = BenchmarkContextHelper.CreateCounter(atomicCounter1, metricName1);
            var counter2 = BenchmarkContextHelper.CreateCounter(atomicCounter2, metricName2);
            var counters = new Dictionary<CounterMetricName, Counter>
            {
                { metricName1, counter1 },
                { metricName2, counter2 }
            };
            var context = new BenchmarkContext(counters, _traceMock.Object);

            var names = new System.Collections.Generic.List<string>(context.CounterNames);

            Assert.Equal(2, names.Count);
            Assert.Contains("counter1", names);
            Assert.Contains("counter2", names);
        }

        [Fact]
        public void Empty_ContextHasNoCounters()
        {
            var context = BenchmarkContext.Empty;

            Assert.NotNull(context);
            Assert.NotNull(context.Trace);
            Assert.False(context.CounterExists("anything"));
        }

        [Fact]
        public void Counters_ReturnsAllCounterValues()
        {
            var atomicCounter = new AtomicCounter(42);
            var metricName = new CounterMetricName("c1");
            var counter = BenchmarkContextHelper.CreateCounter(atomicCounter, metricName);
            var counters = new Dictionary<CounterMetricName, Counter>
            {
                { metricName, counter }
            };
            var context = new BenchmarkContext(counters, _traceMock.Object);

            var allCounters = new System.Collections.Generic.List<Counter>(context.Counters);

            Assert.Single(allCounters);
            Assert.Equal(42L, allCounters[0].Current);
        }
    }

    /// <summary>
    /// Helper to create Counter instances (internal constructor) via reflection.
    /// </summary>
    internal static class BenchmarkContextHelper
    {
        public static Counter CreateCounter(AtomicCounter atomicCounter, CounterMetricName name)
        {
            // Counter constructor is internal, so we use reflection
            var ctor = typeof(Counter).GetConstructors(
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)[0];
            return (Counter)ctor.Invoke(new object[] { atomicCounter, name });
        }
    }
}
