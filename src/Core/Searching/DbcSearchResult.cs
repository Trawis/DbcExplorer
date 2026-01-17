namespace Core.Searching
{
	public sealed class DbcSearchResult
	{
		public DbcResultKindEnum Kind { get; init; }
		public string Display { get; init; } = "";

		public string FileName { get; init; } = "";
		public uint? MessageId { get; init; }
		public string SignalName { get; init; }

		public string AttributeKey { get; init; }
		public string AttributeValue { get; init; }
	}
}
