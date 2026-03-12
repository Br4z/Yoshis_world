using Eto.Drawing;
using Eto.Forms;
using YoshisWorld.Models;

namespace YoshisWorld.Views;


/// <summary>
/// The main menu window where the player selects a difficulty and starts the game.
/// </summary>
public class MenuWindow : Form
{
	private readonly DropDown _difficultyDropDown;

	public MenuWindow()
	{
		Title = "Yoshi's world - Menu";
		MinimumSize = new Size(350, 200);
		Resizable = false;

		_difficultyDropDown = new DropDown
		{
			Items = { "Normal", "Medium", "Hard" },
			SelectedIndex = 0
		};

		var startButton = new Button { Text = "Start game" };
		startButton.Click += OnStartButtonClick;

		Content = new TableLayout
		{
			Padding = 10,
			Spacing = new Size(5, 5),
			Rows = {
				new TableRow(
					new TableCell(new Label { Text = "Select the difficulty:" }, true),
					new TableCell(_difficultyDropDown, true)
				),
				new TableRow(
					new TableCell(startButton, true) { ScaleWidth = true }
				),
				null // Absorbs extra space
			}
		};
	}

	private void OnStartButtonClick(object? sender, EventArgs e)
	{
		var difficulty = _difficultyDropDown.SelectedIndex switch
		{
			0 => Difficulty.Normal,
			1 => Difficulty.Medium,
			2 => Difficulty.Hard,
			_ => throw new InvalidOperationException("Invalid difficulty selected")
		};

		var gameWindow = new GameWindow(difficulty, 8, 8, Player.Green);
		gameWindow.Show();
		Close();
	}
}
