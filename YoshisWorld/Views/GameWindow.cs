using Eto.Drawing;
using Eto.Forms;
using YoshisWorld.Heuristics;
using YoshisWorld.Models;

namespace YoshisWorld.Views;


/// <summary>
/// The main game window with the board grid, tile counters, and control buttons.
/// </summary>
public class GameWindow : Form
{
	private readonly Difficulty _difficulty;
	private readonly Game _game;
	private readonly Minimax _minimax;
	private readonly Player _human;
	private readonly Player _machine;
	private readonly int _rows;
	private readonly int _columns;
	private readonly Panel[,] _gridCells;
	private readonly Label _playerTilesCounter;
	private readonly Label _machineTilesCounter;

	private GameState _gameState;
	private List<Coordinate> _availableHumanTiles;

	public GameWindow(Difficulty difficulty, int columns, int rows, Player human)
	{
		_difficulty = difficulty;
		_columns = columns;
		_rows = rows;
		_human = human;
		_machine = human == Player.Green ? Player.Red : Player.Green;

		_game = new Game(difficulty, rows, columns);
		_minimax = new Minimax(
			new MobilityAndTerritoryHeuristic(_machine, _game),
			_game, _machine);

		_gameState = _game.BuildInitialGameState(null, null);

		// Machine makes the first move
		var firstMove = _minimax.Run(_gameState);
		if (firstMove is not null)
			_gameState = _game.Play(_machine, firstMove, _gameState);
		_availableHumanTiles = _game.GetAvailableTiles(
			_gameState.GetPlayerPosition(_human), _gameState);

		Title = "Yoshi's world - Game";
		MinimumSize = new Size(500, 600);
		Resizable = false;

		int cellWidth = 60;
		int cellHeight = 50;

		// Build grid
		_gridCells = new Panel[rows, columns];
		var gridTable = new TableLayout { Spacing = new Size(2, 2), Padding = 2 };

		for (int i = 0; i < rows; i++)
		{
			var row = new TableRow();
			for (int j = 0; j < columns; j++)
			{
				var panel = new Panel
				{
					Size = new Size(cellWidth, cellHeight),
					BackgroundColor = ColorPalette.FreeTile
				};

				int capturedRow = i;
				int capturedCol = j;
				panel.MouseDown += (_, _) => OnGridCellClicked(capturedCol, capturedRow);

				_gridCells[i, j] = panel;
				row.Cells.Add(new TableCell(panel));
			}
			gridTable.Rows.Add(row);
		}

		// Labels
		_playerTilesCounter = new Label { Text = "Player tiles: 1" };
		_machineTilesCounter = new Label { Text = "Machine tiles: 2" };

		var labelsRow = new TableLayout
		{
			Rows = { new TableRow(
				new TableCell(_playerTilesCounter, true),
				new TableCell(_machineTilesCounter, true)
			)}
		};

		// Buttons
		var menuButton = new Button { Text = "Menu" };
		menuButton.Click += OnMenuButtonClick;

		var newGameButton = new Button { Text = "New game" };
		newGameButton.Click += OnNewGameButtonClick;

		var buttonsRow = new TableLayout
		{
			Rows = { new TableRow(
				new TableCell(menuButton, true),
				new TableCell(newGameButton, true)
			)}
		};

		Content = new TableLayout
		{
			Padding = 5,
			Spacing = new Size(5, 5),
			Rows =
			{
				new TableRow(new TableCell(gridTable)),
				new TableRow(new TableCell(labelsRow)),
				new TableRow(new TableCell(buttonsRow)),
				null // Absorbs extra space so the grid keeps a fixed size.
			}
		};

		UpdateGrid();
	}

	/// <summary>
	/// Returns the appropriate color for a given coordinate based on game state.
	/// </summary>
	private Color GetTileColor(Coordinate coordinate)
	{
		var humanPos = _gameState.GetPlayerPosition(_human);
		var machinePos = _gameState.GetPlayerPosition(_machine);

		if (_availableHumanTiles.Contains(coordinate))
			return ColorPalette.AvailableTile;
		else if (coordinate == humanPos)
			return ColorPalette.GreenYoshi;
		else if (_gameState.GetTiles(_human).Contains(coordinate))
			return ColorPalette.GreenYoshiTile;
		else if (coordinate == machinePos)
			return ColorPalette.RedYoshi;
		else if (_gameState.GetTiles(_machine).Contains(coordinate))
			return ColorPalette.RedYoshiTile;
		else
			return ColorPalette.FreeTile;
	}

	/// <summary>
	/// Updates all grid cell colors based on current game state.
	/// </summary>
	private void UpdateGrid()
	{
		for (int i = 0; i < _rows; i++)
			for (int j = 0; j < _columns; j++)
			{
				var coordinate = new Coordinate(j, i);
				_gridCells[i, j].BackgroundColor = GetTileColor(coordinate);
			}
	}

	/// <summary>
	/// Handles a click on a grid cell.
	/// </summary>
	private void OnGridCellClicked(int x, int y)
	{
		var tile = new Coordinate(x, y);

		if (_availableHumanTiles.Contains(tile))
			Play(tile);
	}

	/// <summary>
	/// Executes a human move followed by the machine's response.
	/// </summary>
	private void Play(Coordinate humanTile)
	{
		_gameState = _game.Play(_human, humanTile, _gameState);

		var machineTile = _minimax.Run(_gameState);
		_availableHumanTiles = _game.GetAvailableTiles(
			_gameState.GetPlayerPosition(_human), _gameState);

		if (_availableHumanTiles.Count == 0)
			while (machineTile is not null)
			{
				_gameState = _game.Play(_machine, machineTile, _gameState);
				machineTile = _minimax.Run(_gameState);
			}
		else if (machineTile is not null)
			_gameState = _game.Play(_machine, machineTile, _gameState);

		_availableHumanTiles = _game.GetAvailableTiles(
			_gameState.GetPlayerPosition(_human), _gameState);

		UpdateGrid();

		_playerTilesCounter.Text = $"Player tiles: {_gameState.GetTiles(_human).Count}";
		_machineTilesCounter.Text = $"Machine tiles: {_gameState.GetTiles(_machine).Count}";

		if (_game.IsGameFinished(_gameState))
			DisplayGameInformation();
	}

	/// <summary>
	/// Shows a dialog with the game results.
	/// </summary>
	private void DisplayGameInformation()
	{
		var difficultyText = _difficulty.ToString().ToLower();
		var winner = _game.GetWinner(_gameState);

		string winnerText = winner switch
		{
			_ when winner == _human => "human",
			_ when winner == _machine => "machine",
			_ => "tie"
		};

		var dialog = new Dialog
		{
			Title = "Game information",
			MinimumSize = new Size(250, 180),
			Resizable = false,
			Content = new StackLayout
			{
				Padding = 10,
				Spacing = 8,
				HorizontalContentAlignment = HorizontalAlignment.Center,
				Items =
				{
					new Label { Text = $"Difficulty: {difficultyText}" },
					new Label { Text = $"Player tiles: {_gameState.GetTiles(_human).Count}" },
					new Label { Text = $"Machine tiles: {_gameState.GetTiles(_machine).Count}" },
					new Label { Text = $"Winner: {winnerText}" },
				}
			}
		};

		dialog.ShowModal(this);
	}

	private void OnMenuButtonClick(object? sender, EventArgs e)
	{
		var menu = new MenuWindow();
		menu.Show();
		Close();
	}

	private void OnNewGameButtonClick(object? sender, EventArgs e)
	{
		var newGame = new GameWindow(_difficulty, _columns, _rows, _human);
		newGame.Show();
		Close();
	}
}
