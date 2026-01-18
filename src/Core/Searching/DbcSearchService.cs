using Core.Parsing;

namespace Core.Searching
{
	public sealed class DbcSearchService : IDbcSearchService
	{
		public IReadOnlyList<DbcSearchResult> Search(IEnumerable<DbcDocument> docs, string query, int limit = 500)
		{
			query = (query ?? "").Trim();
			if (query.Length == 0)
				return Array.Empty<DbcSearchResult>();

			var results = new List<DbcSearchResult>(limit);

			foreach (var doc in docs)
			{
				if (results.Count >= limit)
					break;

				if (Contains(doc.FileName, query))
				{
					results.Add(new DbcSearchResult
					{
						Kind = DbcResultKindEnum.File,
						Display = doc.FileName,
						FileName = doc.FileName
					});

					if (results.Count >= limit)
						break;
				}

				foreach (var n in doc.Nodes)
				{
					if (Contains(n, query))
					{
						results.Add(new DbcSearchResult
						{
							Kind = DbcResultKindEnum.NetworkNode,
							Display = $"{doc.FileName} → BU_ → {n}",
							FileName = doc.FileName
						});

						if (results.Count >= limit)
							break;

						break;
					}
				}

				foreach (var msg in doc.Messages.Values)
				{
					if (results.Count >= limit)
						break;

					var msgDisplay = $"{msg.Id} {msg.Name}";

					if (Contains(msg.Name, query) || msg.Id.ToString().Contains(query, StringComparison.OrdinalIgnoreCase))
					{
						results.Add(new DbcSearchResult
						{
							Kind = DbcResultKindEnum.Message,
							Display = $"{doc.FileName} → {msgDisplay}",
							FileName = doc.FileName,
							MessageId = msg.Id
						});

						if (results.Count >= limit)
							break;
					}

					foreach (var sig in msg.Signals.Values)
					{
						if (results.Count >= limit)
							break;

						if (Contains(sig.Name, query))
						{
							results.Add(new DbcSearchResult
							{
								Kind = DbcResultKindEnum.Signal,
								Display = $"{doc.FileName} → {msgDisplay} → {sig.Name}",
								FileName = doc.FileName,
								MessageId = msg.Id,
								SignalName = sig.Name
							});

							if (results.Count >= limit)
								break;
						}

						foreach (var kv in sig.Attributes)
						{
							if (Contains(kv.Key, query) || Contains(kv.Value, query))
							{
								results.Add(new DbcSearchResult
								{
									Kind = DbcResultKindEnum.SignalAttribute,
									Display = $"{doc.FileName} → {msgDisplay} → {sig.Name} → {kv.Key} = {kv.Value}",
									FileName = doc.FileName,
									MessageId = msg.Id,
									SignalName = sig.Name,
									AttributeKey = kv.Key,
									AttributeValue = kv.Value
								});
								break; // one hit per signal is enough
							}
						}
					}
				}
			}

			return results;
		}

		private static bool Contains(string haystack, string needle) =>
			!string.IsNullOrEmpty(haystack) &&
			haystack.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0;
	}
}
