using App.Forms;
using Core.Parsing;
using Core.Searching;
using Microsoft.Extensions.DependencyInjection;

namespace App
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			ApplicationConfiguration.Initialize();

			var services = new ServiceCollection();

			services.AddSingleton<IDbcParser, DbcParser>();
			services.AddSingleton<IDbcSearchService, DbcSearchService>();
			services.AddSingleton<FrmDbcExplorer>();

			using var provider = services.BuildServiceProvider();

			Application.Run(provider.GetRequiredService<FrmDbcExplorer>());
		}
	}
}