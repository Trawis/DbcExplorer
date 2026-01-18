namespace Core.Parsing
{
	public interface IDbcParser
	{
		DbcDocument Parse(string path, CancellationToken ct = default);
	}
}
