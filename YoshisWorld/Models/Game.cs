namespace YoshisWorld.Models;


/// <summary>
/// Contains all game logic: building initial state, playing moves,
/// determining available tiles, checking game end and finding the winner.
/// </summary>
public class Game(Difficulty difficulty, int rows, int columns)
{
	private static readonly Random random = new();

	public Difficulty Difficulty = difficulty;
	public int Rows { get; } = rows;
	public int Columns { get; } = columns;


	private Coordinate RandomCoordinate() =>
		new(random.Next(Columns), random.Next(Rows));

	private Coordinate RandomCoordinateExcluding(Coordinate excluded)
	{
		Coordinate coordinate;
		do
		{
			coordinate = RandomCoordinate();
		} while (coordinate == excluded);

		return coordinate;
	}

	/// <summary>
	/// Builds the initial game state with randomly placed Yoshis.
	/// </summary>
	public GameState BuildInitialGameState(Coordinate? greenYoshiCoordinate, Coordinate? redYoshiCoordinate)
	{
		var greenYoshi = greenYoshiCoordinate ?? RandomCoordinate();
		var redYoshi = redYoshiCoordinate ?? RandomCoordinateExcluding(greenYoshi);

		if (greenYoshi == redYoshi)
			throw new ArgumentException("Green and Red Yoshi cannot start on the same tile.");

		var freeTiles = new List<Coordinate>();
		var greenYoshiTiles = new List<Coordinate> { greenYoshi };
		var redYoshiTiles = new List<Coordinate> { redYoshi };

		for (int i = 0; i < Rows; i++)
			for (int j = 0; j < Columns; j++)
			{
				var coordinate = new Coordinate(j, i);

				if (coordinate != greenYoshi && coordinate != redYoshi)
					freeTiles.Add(coordinate);
			}

		return new GameState(greenYoshi, redYoshi, freeTiles, greenYoshiTiles, redYoshiTiles);
	}

	/// <summary>
	/// Determines the winner based on who owns more tiles.
	/// </summary>
	public Player? GetWinner(GameState gameState)
	{
		int greenCount = gameState.GetTiles(Player.Green).Count;
		int redCount = gameState.GetTiles(Player.Red).Count;

		if (greenCount > redCount)
			return Player.Green;
		if (redCount > greenCount)
			return Player.Red;
		return null; // Tie
	}

	/// <summary>
	/// Checks whether a coordinate is a valid move destination.
	/// </summary>
	private bool IsValidCoordinateToMoveIn(Coordinate coordinate, GameState gameState)
	{
		int x = coordinate.X;
		int y = coordinate.Y;

		bool isInBoard = y >= 0 && y < Rows && x >= 0 && x < Columns;

		return isInBoard
			&& !gameState.GetTiles(Player.Green).Contains(coordinate)
			&& !gameState.GetTiles(Player.Red).Contains(coordinate);
	}

	/// <summary>
	/// Plays a move: returns a new game state with the player moved to the tile.
	/// </summary>
	public GameState Play(Player player, Coordinate tile, GameState gameState)
	{
		var copy = gameState.Copy();
		copy.MoveToTile(player, tile);
		return copy;
	}

	/// <summary>
	/// Returns the list of available L-shaped (knight) moves from a coordinate.
	/// </summary>
	public List<Coordinate> GetAvailableTiles(Coordinate coordinate, GameState gameState)
	{
		var result = new List<Coordinate>();
		int x = coordinate.X;
		int y = coordinate.Y;
		var freeTiles = gameState.GetTiles(null);

		for (int i = x - 2; i <= x + 2; i++)
			for (int j = y - 2; j <= y + 2; j++)
				if (Math.Abs(i - x) + Math.Abs(j - y) == 3)
				{
					var possibleTile = new Coordinate(i, j);

					if (IsValidCoordinateToMoveIn(possibleTile, gameState)
						&& freeTiles.Contains(possibleTile))
						result.Add(possibleTile);
				}

		return result;
	}

	/// <summary>
	/// Checks if neither player has any available moves.
	/// </summary>
	public bool IsGameFinished(GameState gameState)
	{
		return GetAvailableTiles(gameState.GetPlayerPosition(Player.Green), gameState).Count == 0
			&& GetAvailableTiles(gameState.GetPlayerPosition(Player.Red), gameState).Count == 0;
	}
}
