// Copyright (c) Petabridge <https://petabridge.com/>. All rights reserved.
// Licensed under the Apache 2.0 license. See LICENSE file in the project root for full license information.

using System;
using Xunit;
using NBench.Sdk;

namespace NBench.Tests
{
    public class WarmupDataTests
    {
        // ScenarioId: SCN-af78da45
        [Fact]
        public void Equals_HappyPath()
        {
            var w1 = new WarmupData(10000L, 100L);
            var w2 = new WarmupData(10000L, 100L);
            Assert.True(w1.Equals(w2));
            Assert.Equal(w1, w2);
        }

        [Fact]
        public void Equals_DifferentElapsedTicks_ReturnsFalse()
        {
            var w1 = new WarmupData(10000L, 100L);
            var w2 = new WarmupData(20000L, 100L);
            Assert.False(w1.Equals(w2));
            Assert.NotEqual(w1, w2);
        }

        [Fact]
        public void Equals_DifferentActualRunsMeasured_ReturnsFalse()
        {
            var w1 = new WarmupData(10000L, 100L);
            var w2 = new WarmupData(10000L, 200L);
            Assert.False(w1.Equals(w2));
        }

        // ScenarioId: SCN-8730fcd4
        [Fact]
        public void Equals_DefensiveGuards_NullReturnsTrue()
        {
            var w1 = new WarmupData(10000L, 100L);
            // ReferenceEquals(null, obj) => false
            var result = w1.Equals(null);
            Assert.False(result);
            // Verify that we didn't throw and got a proper boolean
            Assert.IsType<bool>(result);
        }

        [Fact]
        public void Equals_Object_DifferentType_ReturnsFalse()
        {
            var w1 = new WarmupData(10000L, 100L);
            Assert.False(w1.Equals("some string"));
            Assert.False(w1.Equals(42));
        }

        [Fact]
        public void Equals_Object_SameWarmupData_ReturnsTrue()
        {
            var w1 = new WarmupData(10000L, 100L);
            object boxed = new WarmupData(10000L, 100L);
            Assert.True(w1.Equals(boxed));
        }

        // ScenarioId: SCN-01391be9
        [Fact]
        public void GetHashCode_HappyPath()
        {
            var w1 = new WarmupData(10000L, 100L);
            var w2 = new WarmupData(10000L, 100L);
            Assert.Equal(w1.GetHashCode(), w2.GetHashCode());
            // Check determinism
            Assert.Equal(w1.GetHashCode(), w1.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentValues_ProduceDifferentHashes()
        {
            var w1 = new WarmupData(10000L, 100L);
            var w2 = new WarmupData(10000L, 200L);
            // Different ActualRunsMeasured should produce different hashes
            Assert.NotEqual(w1.GetHashCode(), w2.GetHashCode());
        }

        [Fact]
        public void WarmupData_Properties_AreCalculatedCorrectly()
        {
            var ticks = System.Diagnostics.Stopwatch.Frequency; // 1 second worth of ticks
            var runs = 100L;
            var w = new WarmupData(ticks, runs);

            Assert.Equal(ticks, w.ElapsedTicks);
            Assert.Equal(runs, w.ActualRunsMeasured);
            Assert.True(w.ElapsedNanos > 0);
            Assert.True(w.ElapsedSeconds > 0);
            Assert.True(w.NanosPerRun > 0);
            Assert.True(w.EstimatedRunsPerSecond > 0);
        }

        [Fact]
        public void OperatorEquals_WorksCorrectly()
        {
            var w1 = new WarmupData(10000L, 100L);
            var w2 = new WarmupData(10000L, 100L);
            var w3 = new WarmupData(20000L, 100L);
            Assert.True(w1 == w2);
            Assert.False(w1 == w3);
        }

        [Fact]
        public void OperatorNotEquals_WorksCorrectly()
        {
            var w1 = new WarmupData(10000L, 100L);
            var w3 = new WarmupData(20000L, 100L);
            Assert.True(w1 != w3);
        }

        [Fact]
        public void PreWarmup_StaticField_IsValid()
        {
            var pw = WarmupData.PreWarmup;
            Assert.True(pw.ElapsedTicks > 0);
            Assert.True(pw.ActualRunsMeasured > 0);
        }
    }
}
