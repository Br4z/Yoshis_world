namespace YoshisWorld.Models;


/// <summary>
/// Represents a node in the Minimax search tree.
/// </summary>
public class Node(GameState gameState, Node? parent, int depth, NodeType type)
{
	public GameState GameState { get; } = gameState;
	public Node? Parent { get; } = parent;
	public int Depth { get; } = depth;
	public float Utility { get; set; } = type == NodeType.Max ? float.MinValue : float.MaxValue;
	public NodeType Type { get; } = type;

	public override string ToString() =>
		$"Node{{\n\tGreen = {GameState.GetPlayerPosition(Player.Green)}" +
		$"\n\tRed = {GameState.GetPlayerPosition(Player.Red)}" +
		$"\n\tDepth = {Depth}\n\tUtility = {Utility}\n\tType = {Type}\n}}";
}
