using System;
using System.IO;
using NBench.Util;
using Xunit;

namespace NBench.Tests
{
    public class FileNameGeneratorTests
    {
        // ScenarioId: SCN-69af4967
        [Fact]
        public void GenerateFileName_happy_path()
        {
            var dt = new DateTime(2024, 1, 15, 12, 0, 0, DateTimeKind.Utc);
            var result = FileNameGenerator.GenerateFileName("MyBenchmark", ".md", dt);
            Assert.NotNull(result);
            Assert.Contains("MyBenchmark", result);
            Assert.Contains(".md", result);
            Assert.Contains(dt.Ticks.ToString(), result);
        }

        [Fact]
        public void GenerateFileName_WithoutDateTime_ReturnsValidFileName()
        {
            var result = FileNameGenerator.GenerateFileName("TestBenchmark", ".txt");
            Assert.NotNull(result);
            Assert.StartsWith("TestBenchmark-", result);
            Assert.EndsWith(".txt", result);
        }

        // ScenarioId: SCN-db99d5c2
        [Fact]
        public void GenerateFileName_FolderPath_NullOrEmpty_true_ReturnsFileNameWithoutFolder()
        {
            var dt = new DateTime(2024, 1, 15, 12, 0, 0, DateTimeKind.Utc);
            // Test with null folderPath - should return just the file name
            var resultNull = FileNameGenerator.GenerateFileName(null, "BenchName", ".md", dt);
            Assert.NotNull(resultNull);
            Assert.Contains("BenchName", resultNull);
            Assert.DoesNotContain(Path.DirectorySeparatorChar.ToString(), resultNull);

            // Test with empty string
            var resultEmpty = FileNameGenerator.GenerateFileName("", "BenchName", ".md", dt);
            Assert.NotNull(resultEmpty);
            Assert.Contains("BenchName", resultEmpty);
            Assert.DoesNotContain(Path.DirectorySeparatorChar.ToString(), resultEmpty);
        }

        // ScenarioId: SCN-6d842c60
        [Fact]
        public void GenerateFileName_FolderPath_NotEmpty_false_ReturnsCombinedPath()
        {
            var dt = new DateTime(2024, 1, 15, 12, 0, 0, DateTimeKind.Utc);
            var folderPath = Path.Combine("some", "folder");
            var result = FileNameGenerator.GenerateFileName(folderPath, "BenchName", ".md", dt);
            Assert.NotNull(result);
            // Should include the folder path
            Assert.StartsWith(folderPath, result);
            Assert.Contains("BenchName", result);
            Assert.Contains(".md", result);
        }

        [Fact]
        public void GenerateFileName_Format_IsCorrect()
        {
            var dt = new DateTime(2024, 3, 10, 8, 30, 0, DateTimeKind.Utc);
            var result = FileNameGenerator.GenerateFileName("Bench", ".txt", dt);
            var expected = $"Bench-{dt.Ticks}.txt";
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GenerateFileName_WithFolder_CombinesPathCorrectly()
        {
            var dt = new DateTime(2024, 3, 10, 8, 30, 0, DateTimeKind.Utc);
            var folder = "output";
            var result = FileNameGenerator.GenerateFileName(folder, "Bench", ".txt", dt);
            var expectedFileName = $"Bench-{dt.Ticks}.txt";
            var expected = Path.Combine(folder, expectedFileName);
            Assert.Equal(expected, result);
        }
    }
}
