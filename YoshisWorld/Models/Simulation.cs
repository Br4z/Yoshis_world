using YoshisWorld.Heuristics;

namespace YoshisWorld.Models;


/// <summary>
/// Runs automated games between two AI players using different heuristics.
/// </summary>
public class Simulation(Game game)
{
	private readonly Game _game = game;
	private readonly Minimax _greenYoshiMinimax = new(
			new MobilityAndFutureMovesHeuristic(Player.Green, game),
			game, Player.Green);
	private readonly Minimax _redYoshiMinimax = new(
			new MobilityAndTerritoryHeuristic(Player.Red, game),
			game, Player.Red);


	public void Run()
	{
		int greenWins = 0, redWins = 0, ties = 0, gameCount = 0;
		int rows = _game.Rows;
		int columns = _game.Columns;
		int totalTiles = rows * columns;
		int totalGames = totalTiles * (totalTiles - 1);
		Coordinate greenYoshi;
		Coordinate redYoshi;

		for (int i = 0; i < totalTiles; i++)
		{
			int greenYoshiRow = i / columns;
			int greenYoshiColumn = i % columns;
			greenYoshi = new Coordinate(greenYoshiColumn, greenYoshiRow);

			for (int j = 0; j < totalTiles; j++)
			{
				if (j == i)
					continue;

				int redYoshiRow = j / columns;
				int redYoshiColumn = j % columns;
				redYoshi = new Coordinate(redYoshiColumn, redYoshiRow);

				var gameState = _game.BuildInitialGameState(greenYoshi, redYoshi);
				gameCount++;
				Console.WriteLine($"Game {gameCount}/{totalGames}: Green {greenYoshi} vs Red {redYoshi}");

				while (!_game.IsGameFinished(gameState))
				{
					var tile = _redYoshiMinimax.Run(gameState);
					if (tile is not null)
						gameState = _game.Play(Player.Red, tile, gameState);

					tile = _greenYoshiMinimax.Run(gameState);
					if (tile is not null)
						gameState = _game.Play(Player.Green, tile, gameState);
				}

				Player? winner = _game.GetWinner(gameState);

				switch (winner)
				{
					case Player.Green: greenWins++; break;
					case Player.Red: redWins++; break;
					default: ties++; break;
				}
				Console.WriteLine($"  Winner: {winner?.ToString() ?? "Tie"} | Running: G={greenWins} R={redWins} T={ties}");
			}
		}

		Console.WriteLine("Simulation results");
		Console.WriteLine($"Green Yoshi wins: {greenWins}");
		Console.WriteLine($"Red Yoshi wins: {redWins}");
		Console.WriteLine($"Ties: {ties}");
	}
}
