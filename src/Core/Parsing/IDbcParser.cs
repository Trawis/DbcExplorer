namespace Core.Parsing
{
	public interface IDbcParser
	{
		DbcDocument Parse(string path);
	}
}
