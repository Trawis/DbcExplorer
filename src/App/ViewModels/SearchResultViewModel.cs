namespace App.ViewModels
{
	public class SearchResult
	{
		public string Display { get; set; } = "";
		public TreeNode Node { get; set; } = null!;

		public override string ToString() => Display;
	}
}
