using YoshisWorld.Models;

namespace YoshisWorld.Heuristics;


/// <summary>
/// Defines a heuristic evaluation function for the Minimax algorithm.
/// </summary>
public interface IHeuristic
{
	float GetScore(GameState gameState);
}
