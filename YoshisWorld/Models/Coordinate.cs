namespace YoshisWorld.Models;


/// <summary>
/// Represents a 2D coordinate on the game board.
/// </summary>
public record Coordinate(int X, int Y)
{
	public override string ToString() => $"({X},{Y})";
}
