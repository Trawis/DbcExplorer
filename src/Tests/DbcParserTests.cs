using Core.Parsing;
using Xunit;

namespace Tests
{
	public class DbcParserTests
	{
		[Fact]
		public void Parse_ShouldParseNetworkMessagesSignals_AndAssignSignalAttributesCorrectly()
		{
			// Network nodes (BU_)
			// Two messages with the same signal name (temp_1) to ensure no cross-assignment
			// One numeric attribute and one quoted/multi-token attribute value
			var dbc = """
                      VERSION ""
                      BU_: ECU1 ECU2 ACC_Sensor

                      BO_ 887 dc_dc_status: 8 Vector__XXX
                       SG_ temp_1 : 39|8@0+ (1,-40) [-40|215] "deg" Vector__XXX

                      BO_ 888 dc_dc_status_2: 8 Vector__XXX
                       SG_ temp_1 : 7|8@0+ (1,0) [0|255] "deg" Vector__XXX

                      BA_ "GenSigStartValue" SG_ 887 temp_1 0;
                      BA_ "LongText" SG_ 887 temp_1 "hello world";
                      BA_ "GenSigStartValue" SG_ 888 temp_1 123;
                      """;

			var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.dbc");
			File.WriteAllText(tempPath, dbc);

			try
			{
				var parser = new DbcParser();
				var doc = parser.Parse(tempPath);

				Assert.Contains("ECU1", doc.Nodes);
				Assert.Contains("ECU2", doc.Nodes);
				Assert.Contains("ACC_Sensor", doc.Nodes);

				Assert.True(doc.Messages.ContainsKey(887u));
				Assert.True(doc.Messages.ContainsKey(888u));

				Assert.True(doc.Messages[887u].Signals.ContainsKey("temp_1"));
				Assert.True(doc.Messages[888u].Signals.ContainsKey("temp_1"));

				var s887 = doc.Messages[887u].Signals["temp_1"];
				var s888 = doc.Messages[888u].Signals["temp_1"];

				Assert.Equal("0", s887.Attributes["GenSigStartValue"]);
				Assert.Equal("hello world", s887.Attributes["LongText"]);
				Assert.Equal("123", s888.Attributes["GenSigStartValue"]);
			}
			finally
			{
				if (File.Exists(tempPath))
					File.Delete(tempPath);
			}
		}
	}
}
