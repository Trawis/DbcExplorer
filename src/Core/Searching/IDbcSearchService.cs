using Core.Parsing;

namespace Core.Searching
{
	public interface IDbcSearchService
	{
		IReadOnlyList<DbcSearchResult> Search(IEnumerable<DbcDocument> docs, string query, int limit = 500);
	}
}
