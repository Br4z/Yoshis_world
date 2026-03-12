namespace YoshisWorld.Models;


/// <summary>
/// Represents a state of a game, including player and machine positions, and tile ownership.
/// </sumarry>
public class GameState(
		Coordinate? greenYoshi,
		Coordinate? redYoshi,
		List<Coordinate> freeTiles,
		List<Coordinate> greenYoshiTiles,
		List<Coordinate> redYoshiTiles)
{
	public Coordinate? GreenYoshi { get; private set; } = greenYoshi;
	public Coordinate? RedYoshi { get; private set; } = redYoshi;
	public List<Coordinate> FreeTiles { get; } = freeTiles;
	public List<Coordinate> GreenYoshiTiles { get; } = greenYoshiTiles;
	public List<Coordinate> RedYoshiTiles { get; } = redYoshiTiles;


	/// <summary>
	/// Gets the current coordinate of the specified player.
	/// </summary>
	public Coordinate GetPlayerPosition(Player player) => player switch
	{
		Player.Green => GreenYoshi ?? throw new InvalidOperationException("Green Yoshi not placed"),
		Player.Red => RedYoshi ?? throw new InvalidOperationException("Red Yoshi not placed"),
		_ => throw new ArgumentOutOfRangeException(nameof(player))
	};

	/// <summary>
	/// Gets the list of tiles owned by the specified player or free tiles if null.
	/// </summary>
	public List<Coordinate> GetTiles(Player? player) => player switch
	{
		Player.Green => GreenYoshiTiles,
		Player.Red => RedYoshiTiles,
		null => FreeTiles,
		_ => throw new ArgumentOutOfRangeException(nameof(player))
	};

	/// <summary>
	/// Moves the specified player to the given tile.
	/// </summary>
	public void MoveToTile(Player player, Coordinate tile)
	{
		switch (player)
		{
			case Player.Green:
				GreenYoshiTiles.Add(tile);
				GreenYoshi = tile;
				FreeTiles.Remove(tile);
				break;
			case Player.Red:
				RedYoshiTiles.Add(tile);
				RedYoshi = tile;
				FreeTiles.Remove(tile);
				break;
		}
	}

	/// <summary>
	/// Creates a deep copy of this game state.
	/// </summary>
	public GameState Copy() => new(
		GreenYoshi is not null ? GreenYoshi with { } : null,
		RedYoshi is not null ? RedYoshi with { } : null,
		new List<Coordinate>(FreeTiles),
		new List<Coordinate>(GreenYoshiTiles),
		new List<Coordinate>(RedYoshiTiles)
	);
}
