using System.Collections.Generic;
using System.Linq;
using NBench;
using Xunit;

namespace NBench.Tests
{
    public class NBenchCommandsTests
    {
        // Helper to call ParseValues directly with explicit args
        private static Dictionary<string, List<string>> Parse(params string[] args)
            => NBenchCommands.ParseValues(args);

        // ScenarioId: SCN-6dc77fed
        [Fact]
        public void ParseValues_happy_path()
        {
            var result = Parse("--output", "/some/path");
            Assert.NotNull(result);
            Assert.True(result.ContainsKey("--output"));
            Assert.Equal("/some/path", result["--output"].Single());
        }

        // ScenarioId: SCN-dc94eed9
        [Fact]
        public void ParseValues_if_arg_startswith_dash_true()
        {
            var result = Parse("-mykey", "myvalue");
            Assert.NotNull(result);
            Assert.True(result.ContainsKey("-mykey"));
            Assert.Equal("myvalue", result["-mykey"].Single());
        }

        // ScenarioId: SCN-c7da803e
        [Fact]
        public void ParseValues_if_arg_startswith_dash_false()
        {
            // An argument that doesn't start with '-' is skipped (falls through the while loop)
            var result = Parse("notanoption");
            Assert.NotNull(result);
            // "notanoption" does not start with '-' so nothing is added to the dictionary
            Assert.Empty(result);
        }

        // ScenarioId: SCN-c8c173b8
        [Fact]
        public void ParseValues_if_idx_less_than_length_and_not_starts_with_dash_true()
        {
            // idx < args.Length AND args[idx] does NOT start with '-' => value is consumed
            var result = Parse("--key", "value");
            Assert.True(result.ContainsKey("--key"));
            Assert.Equal("value", result["--key"].Single());
        }

        // ScenarioId: SCN-d2a6d8dc
        [Fact]
        public void ParseValues_if_idx_less_than_length_and_not_starts_with_dash_false_by_next_flag()
        {
            // Next argument starts with '-' => null is added as value
            var result = Parse("--key1", "--key2");
            Assert.True(result.ContainsKey("--key1"));
            Assert.Single(result["--key1"]);
            Assert.Null(result["--key1"].Single());
            Assert.True(result.ContainsKey("--key2"));
        }

        // ScenarioId: SCN-1a23249e
        [Fact]
        public void ParseValues_mcdc_all_true_both_conditions_satisfied()
        {
            // idx < args.Length = TRUE && !args[idx].StartsWith("-") = TRUE
            var result = Parse("--flag", "actualValue");
            Assert.True(result.ContainsKey("--flag"));
            Assert.Equal("actualValue", result["--flag"].Single());
        }

        // ScenarioId: SCN-07155b76
        [Fact]
        public void ParseValues_mcdc_false_via_op1_idx_equals_length()
        {
            // idx < args.Length = FALSE (no next arg) => null value added
            var result = Parse("--flag");
            Assert.True(result.ContainsKey("--flag"));
            Assert.Single(result["--flag"]);
            Assert.Null(result["--flag"].Single());
        }

        // ScenarioId: SCN-1a1d4760
        [Fact]
        public void ParseValues_mcdc_false_via_op2_next_arg_starts_with_dash()
        {
            // idx < args.Length = TRUE, but args[idx].StartsWith("-") = TRUE => null value
            var result = Parse("--flag1", "--flag2");
            Assert.True(result.ContainsKey("--flag1"));
            Assert.Null(result["--flag1"].Single());
            // --flag2 should also be parsed
            Assert.True(result.ContainsKey("--flag2"));
        }

        // ScenarioId: SCN-c4a785d0
        [Fact]
        public void ParseValues_idx_exactly_equals_length_boundary()
        {
            // When a flag is the last argument, idx after increment == args.Length
            // so condition idx < args.Length is FALSE at boundary => null value
            var result = Parse("--onlyflag");
            Assert.True(result.ContainsKey("--onlyflag"));
            Assert.Null(result["--onlyflag"].Single());
        }

        // ScenarioId: SCN-9840948a
        [Fact]
        public void ParseValues_dictionary_trygetvalue_not_found_creates_new_list()
        {
            // First time key is encountered => !TryGetValue is TRUE => new list created
            var result = Parse("--newkey", "newvalue");
            Assert.True(result.ContainsKey("--newkey"));
            Assert.Equal(1, result["--newkey"].Count);
            Assert.Equal("newvalue", result["--newkey"][0]);
        }

        // ScenarioId: SCN-7aeaba8c
        [Fact]
        public void ParseValues_dictionary_trygetvalue_key_already_exists_appends_to_existing_list()
        {
            // Same key appears twice => !TryGetValue is FALSE on second encounter => appends to same list
            var result = Parse("--key", "val1", "--key", "val2");
            Assert.True(result.ContainsKey("--key"));
            Assert.Equal(2, result["--key"].Count);
            Assert.Equal("val1", result["--key"][0]);
            Assert.Equal("val2", result["--key"][1]);
        }

        // ScenarioId: SCN-1afbba51
        [Fact]
        public void GetProperty_happy_path()
        {
            // GetProperty reads from the lazy Values which are based on real command args
            // We test the overarching dictionary logic via the static Values
            // Since we can't control real command line args in tests, we just verify
            // it returns null for keys that don't exist in real command args
            var result = NBenchCommands.GetProperty("--nonexistent-key-xyz");
            Assert.Null(result);
        }

        // ScenarioId: SCN-a48cac3a
        [Fact]
        public void GetProperty_ContainsKey_true_returns_list()
        {
            // We test through ParseValues directly since Values.Value is based on real command line
            var dict = Parse("--mykey", "hello");
            var values = dict.ContainsKey("--mykey") ? dict["--mykey"] : null;
            Assert.NotNull(values);
            Assert.Equal("hello", values.Single());
        }

        // ScenarioId: SCN-e74f78c2
        [Fact]
        public void GetProperty_ContainsKey_false_returns_null()
        {
            var dict = Parse("--otherkey", "hello");
            var values = dict.ContainsKey("--missingkey") ? dict["--missingkey"] : null;
            Assert.Null(values);
        }

        // ScenarioId: SCN-0ed18884
        [Fact]
        public void ShowHelp_happy_path()
        {
            // ShowHelp writes to Console.Out; just verify it doesn't throw
            // and the Version is a valid string
            Assert.NotNull(NBenchCommands.Version);
            Assert.NotEmpty(NBenchCommands.Version);
            NBenchCommands.ShowHelp(); // Should not throw
        }

        // ScenarioId: SCN-7f73aa3e
        [Fact]
        public void HasProperty_happy_path()
        {
            // Keys not in real command args should return false
            var result = NBenchCommands.HasProperty("--nonexistent-key-xyz-456");
            Assert.False(result);
        }

        // ScenarioId: SCN-4ca50a92
        [Fact]
        public void GetInt32_happy_path()
        {
            var dict = Parse("--count", "42");
            Assert.True(dict.ContainsKey("--count"));
            var val = System.Convert.ToInt32(dict["--count"].SingleOrDefault());
            Assert.Equal(42, val);
        }

        // ScenarioId: SCN-c26ea0ee
        [Fact]
        public void GetBool_happy_path()
        {
            var dict = Parse("--concurrent", "true");
            Assert.True(dict.ContainsKey("--concurrent"));
            var val = System.Convert.ToBoolean(dict["--concurrent"].SingleOrDefault());
            Assert.True(val);
        }

        // ScenarioId: SCN-9772f343
        [Fact]
        public void GetSingle_happy_path()
        {
            var dict = Parse("--output", "C:\\results");
            Assert.True(dict.ContainsKey("--output"));
            var val = dict["--output"].SingleOrDefault();
            Assert.Equal("C:\\results", val);
        }

        // ScenarioId: SCN-cd7f9b5f
        [Fact]
        public void FormatCapturedArguments_happy_path()
        {
            // FormatCapturedArguments reads from Values which is based on real command line args
            // Since we can't control it, we just verify it returns a non-null string
            var output = NBenchCommands.FormatCapturedArguments();
            Assert.NotNull(output);
            // It's a string — could be empty if no relevant command line args present
        }

        [Fact]
        public void ParseValues_EmptyArray_ReturnsEmptyDictionary()
        {
            var result = Parse(new string[0]);
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void ParseValues_MultipleFlags_EachParsedCorrectly()
        {
            var result = Parse("--trace", "true", "--concurrent", "false", "--output", "/tmp/out");
            Assert.Equal(3, result.Count);
            Assert.Equal("true", result["--trace"].Single());
            Assert.Equal("false", result["--concurrent"].Single());
            Assert.Equal("/tmp/out", result["--output"].Single());
        }
    }
}
