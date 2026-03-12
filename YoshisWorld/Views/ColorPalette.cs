using Eto.Drawing;

namespace YoshisWorld.Views;


/// <summary>
/// Provides the color scheme for all tile types on the game board.
/// </summary>
public static class ColorPalette
{
	public static readonly Color FreeTile = Color.Parse("#6C6C6C");
	public static readonly Color AvailableTile = Color.Parse("#FFFFAF");
	public static readonly Color GreenYoshi = Color.Parse("#5F875F");
	public static readonly Color GreenYoshiTile = Color.Parse("#87AF87");
	public static readonly Color RedYoshi = Color.Parse("#AF5F5F");
	public static readonly Color RedYoshiTile = Color.Parse("#D78787");
}
