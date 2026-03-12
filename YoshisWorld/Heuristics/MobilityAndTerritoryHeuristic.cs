using YoshisWorld.Models;

namespace YoshisWorld.Heuristics;


/// <summary>
/// Evaluates a game state based on the difference in available moves
/// plus the difference in number of painted tiles.
/// </summary>
public class MobilityAndTerritoryHeuristic(Player maximizedPlayer, Game game) : IHeuristic
{
	private readonly Player _maximizedPlayer = maximizedPlayer;
	private readonly Player _minimizedPlayer = maximizedPlayer == Player.Green ? Player.Red : Player.Green;
	private readonly Game _game = game;


	private int AvailableMovesScore(GameState gameState)
	{
		return _game.GetAvailableTiles(gameState.GetPlayerPosition(_maximizedPlayer), gameState).Count
			 - _game.GetAvailableTiles(gameState.GetPlayerPosition(_minimizedPlayer), gameState).Count;
	}

	private float PaintedTilesScore(GameState gameState)
	{
		return gameState.GetTiles(_maximizedPlayer).Count
			 - gameState.GetTiles(_minimizedPlayer).Count;
	}

	public float GetScore(GameState gameState)
	{
		return AvailableMovesScore(gameState) + PaintedTilesScore(gameState);
	}
}
