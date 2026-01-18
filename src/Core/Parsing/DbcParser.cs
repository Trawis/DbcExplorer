namespace Core.Parsing
{
	public class DbcParser : IDbcParser
	{
		public DbcDocument Parse(string path)
		{
			using var reader = File.OpenText(path);
			return ParseInternal(reader, Path.GetFileName(path));
		}

		private DbcDocument ParseInternal(TextReader reader, string fileName)
		{
			var doc = new DbcDocument
			{
				FileName = fileName
			};

			DbcMessage currentMessage = null;

			string rawLine;
			while ((rawLine = reader.ReadLine()) != null)
			{
				var line = rawLine.TrimStart();

				if (line.StartsWith("BU_:"))
				{
					var rest = line.Substring(4).Trim();
					if (rest.Length > 0)
					{
						doc.Nodes.AddRange(rest.Split(' ', StringSplitOptions.RemoveEmptyEntries));
					}
				}
				else if (line.StartsWith("BO_ "))
				{
					var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
					if (parts.Length < 3)
						continue;

					if (!uint.TryParse(parts[1], out var id))
						continue;

					var name = parts[2].TrimEnd(':');

					currentMessage = new DbcMessage
					{
						Id = id,
						Name = name
					};

					doc.Messages[id] = currentMessage;
				}
				else if (line.StartsWith("SG_") && currentMessage != null)
				{
					var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
					if (parts.Length < 2)
						continue;

					var signalName = parts[1];

					currentMessage.Signals[signalName] = new DbcSignal
					{
						Name = signalName
					};
				}
				else if (line.StartsWith("BA_"))
				{
					var firstQuote = line.IndexOf('"');
					var secondQuote = line.IndexOf('"', firstQuote + 1);

					if (firstQuote < 0 || secondQuote < 0)
						continue;

					var attrName = line.Substring(firstQuote + 1, secondQuote - firstQuote - 1);

					var sgIndex = line.IndexOf("SG_", StringComparison.Ordinal);
					if (sgIndex < 0)
						continue;

					var rest = line.Substring(sgIndex + 3).Trim();
					rest = rest.TrimEnd(';').Trim();

					var parts = rest.Split(' ', StringSplitOptions.RemoveEmptyEntries);
					if (parts.Length < 3)
						continue;

					if (!uint.TryParse(parts[0], out var msgId))
						continue;

					var signalName = parts[1];

					// Robust value: take remainder after "<msgId> <signalName>"
					// Find "<msgId> " then "<signalName> " and grab the rest.
					// This keeps quoted strings and multi-token values intact.
					var prefix = parts[0] + " " + parts[1] + " ";
					string value;

					if (rest.StartsWith(prefix, StringComparison.Ordinal))
					{
						value = rest.Substring(prefix.Length).Trim();
					}
					else
					{
						value = parts[2];
					}

					if (value.Length >= 2 && value[0] == '"' && value[^1] == '"')
						value = value.Substring(1, value.Length - 2);

					if (doc.Messages.TryGetValue(msgId, out var msg) &&
						msg.Signals.TryGetValue(signalName, out var signal))
					{
						signal.Attributes[attrName] = value;
					}
				}
			}

			return doc;
		}
	}
}
