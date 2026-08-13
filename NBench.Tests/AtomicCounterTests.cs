using System.Threading;
using NBench.Util;
using Xunit;

namespace NBench.Tests
{
    public class AtomicCounterTests
    {
        // ScenarioId: SCN-3f105279
        [Fact]
        public void Increment_happy_path()
        {
            var counter = new AtomicCounter(0);
            counter.Increment();
            Assert.Equal(1L, counter.Current);
        }

        [Fact]
        public void Increment_WithValue_AddsThatValue()
        {
            var counter = new AtomicCounter(10);
            counter.Increment(5);
            Assert.Equal(15L, counter.Current);
        }

        [Fact]
        public void Increment_MultipleTimesFromSeed_AccumulatesCorrectly()
        {
            var counter = new AtomicCounter(100);
            counter.Increment();
            counter.Increment();
            counter.Increment();
            Assert.Equal(103L, counter.Current);
        }

        // ScenarioId: SCN-ec11aa1a
        [Fact]
        public void Decrement_happy_path()
        {
            var counter = new AtomicCounter(5);
            counter.Decrement();
            Assert.Equal(4L, counter.Current);
        }

        [Fact]
        public void Decrement_WithValue_SubtractsThatValue()
        {
            var counter = new AtomicCounter(20);
            counter.Decrement(7);
            Assert.Equal(13L, counter.Current);
        }

        [Fact]
        public void Decrement_BelowZero_AllowsNegative()
        {
            var counter = new AtomicCounter(0);
            counter.Decrement();
            Assert.Equal(-1L, counter.Current);
        }

        // ScenarioId: SCN-e4cf208e
        [Fact]
        public void GetAndIncrement_happy_path()
        {
            var counter = new AtomicCounter(0);
            var previousValue = counter.GetAndIncrement();
            Assert.Equal(0L, previousValue);
            Assert.Equal(1L, counter.Current);
        }

        [Fact]
        public void GetAndIncrement_ReturnsPreviousValue_NotNextValue()
        {
            var counter = new AtomicCounter(10);
            var returnedValue = counter.GetAndIncrement();
            // Should return old value (10), not new value (11)
            Assert.Equal(10L, returnedValue);
            Assert.Equal(11L, counter.Current);
        }

        [Fact]
        public void Constructor_WithSeed_SetsCurrentToSeed()
        {
            var counter = new AtomicCounter(42);
            Assert.Equal(42L, counter.Current);
        }

        [Fact]
        public void Constructor_DefaultSeed_IsZero()
        {
            var counter = new AtomicCounter();
            Assert.Equal(0L, counter.Current);
        }
    }
}
