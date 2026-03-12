using YoshisWorld.Models;

namespace YoshisWorld.Heuristics;


/// <summary>
/// Evaluates a game state based on the difference in available moves
/// plus the total number of future moves from each available tile.
/// </summary>
public class MobilityAndFutureMovesHeuristic(Player maximizedPlayer, Game game) : IHeuristic
{
	private readonly Player _maximizedPlayer = maximizedPlayer;
	private readonly Player _opponent = maximizedPlayer == Player.Green ? Player.Red : Player.Green;
	private readonly Game _game = game;


	private int AvailableMovesScore(GameState gameState)
	{
		return _game.GetAvailableTiles(gameState.GetPlayerPosition(_maximizedPlayer), gameState).Count
			 - _game.GetAvailableTiles(gameState.GetPlayerPosition(_opponent), gameState).Count;
	}

	private int FutureMovesScore(GameState gameState)
	{
		var availableTiles = _game.GetAvailableTiles(gameState.GetPlayerPosition(_maximizedPlayer), gameState);

		int score = 0;
		foreach (var move in availableTiles)
			score += _game.GetAvailableTiles(move, gameState).Count;

		return score;
	}

	public float GetScore(GameState gameState)
	{
		return AvailableMovesScore(gameState) + FutureMovesScore(gameState);
	}
}
