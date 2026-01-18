using Core.Parsing;

namespace App.Helpers
{
	public static class DbcMetricsExtensions
	{
		public static void Accumulate(this DbcParseMetrics m, DbcDocument doc)
		{
			m.TotalNodes += doc.Nodes.Count;
			m.TotalMessages += doc.Messages.Count;

			foreach (var msg in doc.Messages.Values)
			{
				m.TotalSignals += msg.Signals.Count;

				foreach (var sig in msg.Signals.Values)
				{
					m.TotalSignalAttributes += sig.Attributes.Count;
				}
			}
		}
	}
}
