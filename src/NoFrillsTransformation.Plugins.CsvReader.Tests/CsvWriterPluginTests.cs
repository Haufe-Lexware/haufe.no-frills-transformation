using LumenWorks.Framework.IO;
using LumenWorks.Framework.IO.Csv;
using NoFrillsTransformation.Interfaces;
using NoFrillsTransformation.Plugins.Csv;
using Xunit;
using LumenCsvReader = LumenWorks.Framework.IO.Csv.CsvReader;

namespace NoFrillsTransformation.Plugins.CsvReader.Tests
{
    public class CsvWriterPluginTests
    {
        [Theory]
        [InlineData("a\rb", "\"a\rb\"")]
        [InlineData("a\r\nb", "\"a\r\nb\"")]
        [InlineData("plain", "plain")]
        [InlineData("a\nb", "\"a\nb\"")]
        [InlineData("a;b", "\"a;b\"")]
        [InlineData("a\"b", "\"a\"\"b\"")]
        public void WriteRecord_RoundTripsValues(string value, string expectedField)
        {
            string path = Path.Combine(Path.GetTempPath(), $"nft-csv-{Guid.NewGuid():N}.csv");
            try
            {
                var context = new TestContext();
                using (var writer = new CsvWriterPlugin(context, "file://" + path, ["Value", "Other"], [0, 0], "delim=';' utf8bom='false'"))
                {
                    writer.WriteRecord([value, "tail"]);
                }

                Assert.Equal($"Value;Other{Environment.NewLine}{expectedField};tail{Environment.NewLine}", File.ReadAllText(path));

                using var reader = new LumenCsvReader(
                    new StreamReader(path), true, ';', LumenCsvReader.DefaultQuote, LumenCsvReader.DefaultEscape,
                    LumenCsvReader.DefaultComment, ValueTrimmingOptions.None, LumenCsvReader.DefaultBufferSize);
                Assert.True(reader.ReadNextRecord());
                Assert.Equal(value, reader[0]);
                Assert.Equal("tail", reader[1]);
                Assert.False(reader.ReadNextRecord());
            }
            finally
            {
                File.Delete(path);
            }
        }

        private sealed class TestContext : IContext
        {
            public string ResolveFileName(string filePath) => filePath;
            public string ResolveFileName(string filePath, bool hasToExist) => filePath;
            public string ConfigFileName => throw new NotSupportedException();
            public ILogger Logger { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public ISourceReader SourceReader { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public ISourceTransformer? Transformer { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public ITargetWriter TargetWriter { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public ITargetWriter? FilterTargetWriter { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public bool HasLookupMap(string id) => throw new NotSupportedException();
            public ILookupMap GetLookupMap(string id) => throw new NotSupportedException();
            public bool HasOperator(string name) => throw new NotSupportedException();
            public IOperator GetOperator(string name) => throw new NotSupportedException();
            public Stack<ParameterContext> ParameterStack => throw new NotSupportedException();
            public int SourceRecordsRead => throw new NotSupportedException();
            public int SourceRecordsFiltered => throw new NotSupportedException();
            public int SourceRecordsProcessed => throw new NotSupportedException();
            public int TargetRecordsWritten => throw new NotSupportedException();
            public bool InTransform => throw new NotSupportedException();
            public Dictionary<string, string> Parameters => throw new NotSupportedException();
            public string ReplaceParameters(string input) => throw new NotSupportedException();
            public bool CurrentRecordMatchesFilter(IEvaluator eval) => throw new NotSupportedException();
        }
    }
}
