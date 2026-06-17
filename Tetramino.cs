using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Serialization;

namespace Tetris_Clone
{
	internal class Tetramino
	{
		private static Random rand = new Random();

		private static List<TetraminoShape> TetraminoShapes = new List<TetraminoShape>() {
			TetraminoShape.I,
			TetraminoShape.O,
			TetraminoShape.T,
			TetraminoShape.J,
			TetraminoShape.L,
			TetraminoShape.S,
			TetraminoShape.Z
		};

		private TetraminoShape shape;

		public static Tetramino currentTetramino = null;

		private int[,] BlockPositions = new int[4, 2];

		private BlockColor color;

		/// <summary>
		/// Attempts to spawn a tetramino of the specified shape at the top of the screen.
		/// </summary>
		/// <param name="array">The game's block matrix.</param>>
		/// <param name="shape">TetraminoShape that you want to spawn</param>
		/// <returns>Returns true if the spawning is successful, false otherwise. Spawning will fail if there is not enough room.</returns>
		public static bool SpawnTetramino(Block[,] blockArray) {
			TetraminoShape shape = rand.GetItems(CollectionsMarshal.AsSpan(TetraminoShapes), 1)[0];
			currentTetramino = new Tetramino();
			switch (shape)
			{
				case TetraminoShape.I:
					currentTetramino.color = BlockColor.BLUE;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 3;
					currentTetramino.BlockPositions[0, 1] = 0;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 4;
					currentTetramino.BlockPositions[1, 1] = 0;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 5;
					currentTetramino.BlockPositions[2, 1] = 0;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 6;
					currentTetramino.BlockPositions[3, 1] = 0;
					return currentTetramino.PlaceBlocks(blockArray);
				case TetraminoShape.O:
					currentTetramino.color = BlockColor.YELLOW;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 4;
					currentTetramino.BlockPositions[0, 1] = 0;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 5;
					currentTetramino.BlockPositions[1, 1] = 0;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 4;
					currentTetramino.BlockPositions[2, 1] = 1;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 5;
					currentTetramino.BlockPositions[3, 1] = 1;
					return currentTetramino.PlaceBlocks(blockArray);
				case TetraminoShape.L:
					currentTetramino.color = BlockColor.ORANGE;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 5;
					currentTetramino.BlockPositions[0, 1] = 0;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 3;
					currentTetramino.BlockPositions[1, 1] = 1;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 4;
					currentTetramino.BlockPositions[2, 1] = 1;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 5;
					currentTetramino.BlockPositions[3, 1] = 1;
					return currentTetramino.PlaceBlocks(blockArray);
				case TetraminoShape.J:
					currentTetramino.color = BlockColor.DARKBLUE;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 3;
					currentTetramino.BlockPositions[0, 1] = 0;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 3;
					currentTetramino.BlockPositions[1, 1] = 1;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 4;
					currentTetramino.BlockPositions[2, 1] = 1;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 5;
					currentTetramino.BlockPositions[3, 1] = 1;
					return currentTetramino.PlaceBlocks(blockArray);
				case TetraminoShape.Z:
					currentTetramino.color = BlockColor.RED;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 3;
					currentTetramino.BlockPositions[0, 1] = 0;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 4;
					currentTetramino.BlockPositions[1, 1] = 0;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 4;
					currentTetramino.BlockPositions[2, 1] = 1;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 5;
					currentTetramino.BlockPositions[3, 1] = 1;
					return currentTetramino.PlaceBlocks(blockArray);
				case TetraminoShape.S:
					currentTetramino.color = BlockColor.GREEN;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 4;
					currentTetramino.BlockPositions[0, 1] = 0;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 5;
					currentTetramino.BlockPositions[1, 1] = 0;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 3;
					currentTetramino.BlockPositions[2, 1] = 1;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 4;
					currentTetramino.BlockPositions[3, 1] = 1;
					return currentTetramino.PlaceBlocks(blockArray);
				case TetraminoShape.T:
					currentTetramino.color = BlockColor.PINK;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 4;
					currentTetramino.BlockPositions[0, 1] = 0;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 3;
					currentTetramino.BlockPositions[1, 1] = 1;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 4;
					currentTetramino.BlockPositions[2, 1] = 1;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 5;
					currentTetramino.BlockPositions[3, 1] = 1;
					return currentTetramino.PlaceBlocks(blockArray);
			}
			return false;
		}

		/// <summary>
		/// Places blocks on the matrix if the location does not already contain blocks.
		/// </summary>
		/// <param name="blockArray"></param>
		/// <returns>Returns false if unable to place blocks (obstructed)</returns>
		private bool PlaceBlocks(Block[,] blockArray) {
			if (!IsObstructed(blockArray))
			{
				for (int i = 0; i < 4; i++)
				{
					System.Diagnostics.Debug.WriteLine("Placing block...");
					blockArray[BlockPositions[i, 0], BlockPositions[i, 1]] = new Block { Color = color };
				}
				return true;
			}
			return false;
		}
		
		/// <summary>
		/// Checks if the current coordinates of the tetramino are already occupied by other blocks.
		/// </summary>
		/// <param name="blockArray">The array representing the game matrix.</param>
		/// <returns>true if the location is obstructed, false otherwise.</returns>
		private bool IsObstructed(Block[,] blockArray)
		{
			for (int i = 0; i < 4; i++)
			{
				if (blockArray[BlockPositions[i, 0], BlockPositions[i, 1]] != null) {
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Checks whether the blocks below the tetramino's current location are occupied by blocks not belonging to this tetramino, or if the bottom of the matrix.
		/// </summary>
		/// <param name="blockArray"></param>
		/// <returns>Whether the space below the tetramino is obstructive or not.</returns>
		private bool IsObstructedBelow(Block[,] blockArray)
		{
			for (int i = 0; i < 4; i++)
			{
				// If one of the bocks is touching the bottom of the matrix, it is obstructed.
				if (BlockPositions[i, 1] >= 19) {
					return true;
				}
				// Check to see if any blocks below blocks in the tetramino are not empty and are not a part of the current tetramino. If it is considered obstructed.
				if (blockArray[BlockPositions[i, 0], BlockPositions[i, 1] + 1] != null && !IsPositionInTetramino(BlockPositions[i, 0], BlockPositions[i, 1] + 1))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Checks whether the input position is a part of the current tetramino
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns>Whether or not the current position is part of the tetramino.</returns>
		private bool IsPositionInTetramino(int x, int y) {
			for (int i = 0; i < 4; i++) { 
				if (BlockPositions[i, 0] == x && BlockPositions[i, 1] == y)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Makes the current tetramino fall down a step if it is unobstructed.
		/// </summary>
		/// <param name="blockArray"></param>
		/// <returns>Whether the action of falling down was performed or not.</returns>
		public bool FallDown(Block[,] blockArray) {
			// Check if space below tetramino is obstructing it
			if (!IsObstructedBelow(blockArray)) {
				// Remove each block from the matrix
				for (int i = 0; i < 4; i++)
				{
					blockArray[BlockPositions[i, 0], BlockPositions[i, 1]] = null;
				}
				// Re-add the blocks to the matrix one position lower. 
				for (int i = 0; i < 4; i++)
				{
					blockArray[BlockPositions[i, 0], BlockPositions[i, 1] + 1] = new Block { Color = color };
					BlockPositions[i, 1] += 1;
				}
				return true;
			}
			return false;
		}
	}
}
