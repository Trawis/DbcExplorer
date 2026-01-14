using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;

namespace Core.Parsing
{
	public class DbcParser
	{
		public DbcDocument Parse(string path)
		{
			var doc = new DbcDocument
			{
				FileName = Path.GetFileName(path)
			};

			DbcMessage? currentMessage = null;

			foreach (var line in File.ReadLines(path))
			{
				if (line.TrimStart().StartsWith("BO_ "))
				{
					Debug.WriteLine("Line starts with BO_");

					var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

					var id = uint.Parse(parts[1]); //TODO: Use TryParse and handle errors
					var name = parts[2].TrimEnd(':');

					currentMessage = new DbcMessage
					{
						Id = id,
						Name = name
					};

					doc.Messages[id] = currentMessage;
				}
				else if (line.TrimStart().StartsWith("SG_") && currentMessage != null)
				{
					Debug.WriteLine("Line starts with SG_; CurrentMessage is not NULL");

					var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
					var signalName = parts[1];

					currentMessage.Signals[signalName] = new DbcSignal
					{
						Name = signalName
					};
				}
				else if (line.TrimStart().StartsWith("BA_")) // TODO: Better handle SG
				{
					Debug.WriteLine("Line starts with BA_;");

					// BA_ "AttrName" SG_ 100 Speed 12;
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
					var value = parts[2];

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
