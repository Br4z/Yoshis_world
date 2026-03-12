using YoshisWorld.Heuristics;

namespace YoshisWorld.Models;


/// <summary>
/// Implements the Minimax algorithm with depth-limited search.
/// </summary>
public class Minimax(IHeuristic heuristic, Game game, Player maximizedPlayer)
{
	private readonly IHeuristic _heuristic = heuristic;
	private readonly Game _game = game;
	private readonly Player _maximizedPlayer = maximizedPlayer;
	private readonly int _maxDepth = game.Difficulty switch
		{
			Difficulty.Normal => 2,
			Difficulty.Medium => 4,
			Difficulty.Hard => 6,
			_ => throw new ArgumentOutOfRangeException()
		};


	/// <summary>
	/// Expands a node in the search tree.
	/// </summary>
	private void ExpandNode(Node node, List<Node> list)
	{
		int depth = node.Depth;

		if (depth > _maxDepth)
			return;

		var gameState = node.GameState;

		Player player;
		NodeType childType;

		if (node.Type == NodeType.Max)
		{
			player = _maximizedPlayer;
			childType = NodeType.Min;
		}
		else
		{
			player = _maximizedPlayer == Player.Green ? Player.Red : Player.Green;
			childType = NodeType.Max;
		}

		if (_game.IsGameFinished(gameState) || depth == _maxDepth)
			node.Utility = _heuristic.GetScore(gameState);
		else
		{
			var availableTiles = _game.GetAvailableTiles(gameState.GetPlayerPosition(player), gameState);

			if (availableTiles.Count != 0)
				foreach (var tile in availableTiles)
				{
					var newGameState = _game.Play(player, tile, node.GameState.Copy());
					list.Add(new Node(newGameState, node, depth + 1, childType));
				}
			else
				list.Add(new Node(gameState, node, depth + 1, childType));
		}
	}

	/// <summary>
	/// Runs the Minimax algorithm and returns the best move coordinate or null if none.
	/// </summary>
	public Coordinate? Run(GameState gameState)
	{
		var root = new Node(gameState, null, 0, NodeType.Max);
		var list = new List<Node> { root };

		for (int i = 0; i < list.Count; i++)
			ExpandNode(list[i], list);

		list.Reverse();

		Coordinate? bestMove = null;

		for (int i = 0; i < list.Count - 1; i++)
		{
			var node = list[i];
			float nodeUtility = node.Utility;

			var parent = node.Parent!;
			float parentUtility = parent.Utility;

			if (parent.Type == NodeType.Max)
			{
				if (nodeUtility > parentUtility)
				{
					parent.Utility = nodeUtility;

					if (parent == root)
						bestMove = node.GameState.GetPlayerPosition(_maximizedPlayer);
				}
			}
			else if (nodeUtility < parentUtility)
				parent.Utility = nodeUtility;
		}

		return bestMove;
	}
}
