# Yoshi's world

A C# reimplementation of the [original Java project](https://github.com/LONG-TERM-EFFECTS-OF-SUFFERING/Yoshis_world) using [Eto.Forms](https://github.com/picoe/Eto) for the GUI. This version includes several improvements over the original:

- No asset files required: the board uses colored tiles instead of image assets.

- C# records for value types: `Coordinate` is a `record`, providing correct `Equals`, `GetHashCode`, and `ToString` for free (the Java version overrides `equals` but not `hashCode`).

- Descriptive heuristic names: `MobilityAndFutureMovesHeuristic` and `MobilityAndTerritoryHeuristic` instead of `Heuristic1` and `Heuristic2`.

- Interface-based heuristics: uses `IHeuristic` instead of an abstract class.

- Exhaustive simulation mode: tests every possible pair of starting positions instead of random placements.

- Primary constructors and pattern matching: leverages modern C# features for cleaner code.

## Statement

Yoshi's world is a game between two opponents in which each player controls a Yoshi (green or red) that moves like a knight on a chessboard. The tiles reached by each Yoshi are painted in their color and cannot be used by either player. When a player has no available moves, the opponent continues playing. The game ends when neither player has any moves left. The winner is the player who paints more tiles with their color.

There are three difficulties:

1. Normal: minimax tree with depth 2.

2. Medium: minimax tree with depth 4.

3. Hard: minimax tree with depth 6.

## Result

Beetween `MobilityAndFutureMovesHeuristic` and `MobilityAndTerritoryHeuristic`, the second one is the best, with the following results in the simulation:

```
Simulation results
MobilityAndFutureMovesHeuristic wins: 0
MobilityAndTerritoryHeuristic wins: 1867
Ties: 2165
```

## Build and run

> Requires [.NET 10 SDK](https://dotnet.microsoft.com/download) or later.

1. Clone the repository:

	```bash
	git clone https://github.com/LONG-TERM-EFFECTS-OF-SUFFERING/Yoshis_world.git
	cd Yoshis_world/YoshisWorld
	```

2. Restore dependencies and build:

	```bash
	dotnet build
	```

3. Run the game (GUI mode):

	```bash
	dotnet run --project YoshisWorld -- 0
	```

4. Run the simulation (headless):

	```bash
	dotnet run --project YoshisWorld
	```
