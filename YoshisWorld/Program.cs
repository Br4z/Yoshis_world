using Eto.Forms;
using YoshisWorld.Models;
using YoshisWorld.Views;

namespace YoshisWorld;


public static class Program
{
	[STAThread]
	public static void Main(string[] args)
	{
		if (args.Length > 0 && args[0] == "0")
		{
			var platform = OperatingSystem.IsWindows()
				? Eto.Platforms.Wpf
				: Eto.Platforms.Gtk;

			new Application(platform).Run(new MenuWindow());
		}
		else
		{
			var game = new Game(Difficulty.Hard, 8, 8);
			var simulation = new Simulation(game);
			simulation.Run();
		}
	}
}
