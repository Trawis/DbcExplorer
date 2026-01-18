namespace App.Helpers
{
	public sealed class DbcParseMetrics
	{
		public int FilesSelected { get; set; }
		public int FilesParsedOk { get; set; }
		public int FilesFailed { get; set; }

		public long TotalNodes { get; set; }
		public long TotalMessages { get; set; }
		public long TotalSignals { get; set; }
		public long TotalSignalAttributes { get; set; }

		public TimeSpan ParseTime { get; set; }
		public TimeSpan UiBuildTime { get; set; }

		public override string ToString()
		{
			return
				$"Files: {FilesParsedOk}/{FilesSelected} ok, {FilesFailed} failed | " +
				$"Nodes: {TotalNodes:n0} | Msg: {TotalMessages:n0} | Sig: {TotalSignals:n0} | Attr: {TotalSignalAttributes:n0} | " +
				$"Parse: {ParseTime.TotalMilliseconds:0} ms | UI: {UiBuildTime.TotalMilliseconds:0} ms";
		}
	}
}
