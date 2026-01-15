using Core.Parsing;
using Xunit;

namespace Tests
{
	public class DbcParserTests
	{
		[Fact]
		public void Parse_ShouldAssignSignalAttribute_ToCorrectSignal()
		{
			// Arrange: minimal DBC with message + signal + signal attribute
			var dbc = """
                      VERSION ""
                      BO_ 887 dc_dc_status: 8 Vector__XXX
                       SG_ temp_1 : 39|8@0+ (1,-40) [-40|215] "deg" Vector__XXX
                      BA_ "GenSigStartValue" SG_ 887 temp_1 0;
                      """;

			var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.dbc");
			File.WriteAllText(tempPath, dbc);

			try
			{
				var parser = new DbcParser();

				var doc = parser.Parse(tempPath);

				Assert.True(doc.Messages.ContainsKey(887u));
				Assert.True(doc.Messages[887u].Signals.ContainsKey("temp_1"));
				Assert.True(doc.Messages[887u].Signals["temp_1"].Attributes.ContainsKey("GenSigStartValue"));
				Assert.Equal("0", doc.Messages[887u].Signals["temp_1"].Attributes["GenSigStartValue"]);
			}
			finally
			{
				if (File.Exists(tempPath))
					File.Delete(tempPath);
			}
		}
	}
}
