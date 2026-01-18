namespace Core.Parsing
{
	public class DbcDocument
	{
		public string FullPath { get; set; } = "";
		public string FileName { get; set; } = "";
		public List<string> Nodes { get; } = [];
		public Dictionary<uint, DbcMessage> Messages { get; } = [];
	}

	public class DbcMessage
	{
		public uint Id { get; set; }
		public string Name { get; set; } = "";
		public Dictionary<string, DbcSignal> Signals { get; } = [];
	}

	public class DbcSignal
	{
		public string Name { get; set; } = "";
		public Dictionary<string, string> Attributes { get; } = [];
	}
}
