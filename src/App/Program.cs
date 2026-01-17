using App.Forms;
using Core.Parsing;
using Core.Searching;

namespace App
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			ApplicationConfiguration.Initialize();
			Application.Run(new FrmDbcExplorer(
				new DbcParser(),
				new DbcSearchService()
			));
		}
	}
}