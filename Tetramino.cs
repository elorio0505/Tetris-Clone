using System;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Serialization;

namespace Tetris_Clone
{
	internal class Tetramino
	{
		private static Random rand = new Random();
		private static List<TetraminoShape> bag = new List<TetraminoShape>(7);

		// Piece rotation mappings
		private Dictionary<int, int[,]> zRotationMappings = new()
			{
				{ 0, new int[4, 2] { {0, 0}, {1, -1}, {-1, -1}, {-2, 0} } },
				{ 1, new int[4, 2] { {0, 0}, {1, 1}, {1, -1}, { 0, -2 } } },
				{ 2, new int[4, 2] { {0, 0}, {-1, 1}, {1, 1}, {2, 0} } },
				{ 3, new int[4, 2] { {0, 0}, {-1, -1}, {-1, 1}, {0, 2} } }
			};
		private Dictionary<int, int[,]> sRotationMappings = new()
			{	
				{ 0, new int[4, 2] { {0, 0}, {1, -1}, {1, 1}, {0, 2} } },
				{ 1, new int[4, 2] { {0, 0}, {1, 1}, {-1, 1}, { -2, 0} } },
				{ 2, new int[4, 2] { {0, 0}, {-1, 1}, {-1, -1}, {0, -2} } },
				{ 3, new int[4, 2] { {0, 0}, {-1, -1}, {1, -1}, { 2, 0} } }
			};
		private Dictionary<int, int[,]> iRotationMappings = new()
				{
					{ 0, new int[4, 2] { {0, 0}, {1, -1}, {-1, 1}, {-2, 2} } },
					{ 1, new int[4, 2] { {0, 0}, {1, 1}, {-1, -1}, {-2, -2} } },
					{ 2, new int[4, 2] { {0, 0}, {-1, 1}, {1, -1}, {2, -2} } },
					{ 3, new int[4, 2] { {0, 0}, {-1, -1}, {1, 1}, {2, 2} } }
				};
		private Dictionary<int, int[,]> tRotationMappings = new()
				{
					{ 0, new int[4, 2] { {0, 0}, {1, -1}, {1, 1}, {-1, 1} } },
					{ 1, new int[4, 2] { {0, 0}, {1, 1}, {-1, 1}, {-1, -1} } },
					{ 2, new int[4, 2] { {0, 0}, {-1, 1}, {-1, -1}, {1, -1} } },
					{ 3, new int[4, 2] { {0, 0}, {-1, -1}, {1, -1}, {1, 1} } }
				};
		private Dictionary<int, int[,]> lRotationMappings = new()
				{
					{ 0, new int[4, 2] { {0, 0}, {1, -1}, {-1, 1}, {0, 2} } },
					{ 1, new int[4, 2] { {0, 0}, {1, 1}, {-1, -1}, {-2, 0} } },
					{ 2, new int[4, 2] { {0, 0}, {-1, 1}, {1, -1}, {0, -2} } },
					{ 3, new int[4, 2] { {0, 0}, {-1, -1}, {1, 1}, {2, 0} } }
				};
		private Dictionary<int, int[,]> jRotationMappings = new()
				{
					{ 0, new int[4, 2] { {0, 0}, {-1, 1}, {1, -1}, {2, 0} } },
					{ 1, new int[4, 2] { {0, 0}, {-1, -1}, {1, 1}, {0, 2} } },
					{ 2, new int[4, 2] { {0, 0}, {1, -1}, {-1, 1}, {-2, 0} } },
					{ 3, new int[4, 2] { {0, 0}, {1, 1}, {-1, -1}, {0, -2} } }
				};

		private static List<TetraminoShape> TetraminoShapes = new List<TetraminoShape>() {
			TetraminoShape.I,
			TetraminoShape.O,
			TetraminoShape.T,
			TetraminoShape.J,
			TetraminoShape.L,
			TetraminoShape.S,
			TetraminoShape.Z
		};

		// Current Tetromino data
		public static Tetramino currentTetramino = null;
		private int[,] BlockPositions = new int[4, 2];
		private TetraminoShape shape;
		private BlockColor color;
		private int rotationState;

		/// <summary>
		/// Attempts to spawn a tetramino of the specified shape at the top of the screen.
		/// </summary>
		/// <param name="array">The game's block matrix.</param>>
		/// <param name="shape">TetraminoShape that you want to spawn</param>
		/// <returns>Returns true if the spawning is successful, false otherwise. Spawning will fail if there is not enough room.</returns>
		public static bool SpawnTetramino(Block[,] blockArray) {
			// Rudimentary 7 bag system to not repeat pieces too much
			if (bag.Count == 0) {
				for (int i = 0; i < bag.Capacity; i++)
				{
					bag.Add(TetraminoShapes[i]);
				}
			}
			int randomIndex = rand.Next(bag.Count);
			TetraminoShape poppedShape = bag[randomIndex];
			bag.RemoveAt(randomIndex);
			currentTetramino = new Tetramino();
			currentTetramino.shape = poppedShape;
			currentTetramino.rotationState = 0;
			switch (currentTetramino.shape)
			{
				case TetraminoShape.I:
					currentTetramino.color = BlockColor.BLUE;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 4;
					currentTetramino.BlockPositions[0, 1] = 0;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 3;
					currentTetramino.BlockPositions[1, 1] = 0;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 5;
					currentTetramino.BlockPositions[2, 1] = 0;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 6;
					currentTetramino.BlockPositions[3, 1] = 0;
					return currentTetramino.SpawnBlocks(blockArray);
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
					return currentTetramino.SpawnBlocks(blockArray);
				case TetraminoShape.L:
					currentTetramino.color = BlockColor.ORANGE;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 4;
					currentTetramino.BlockPositions[0, 1] = 1;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 3;
					currentTetramino.BlockPositions[1, 1] = 1;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 5;
					currentTetramino.BlockPositions[2, 1] = 1;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 5;
					currentTetramino.BlockPositions[3, 1] = 0;
					return currentTetramino.SpawnBlocks(blockArray);
				case TetraminoShape.J:
					currentTetramino.color = BlockColor.DARKBLUE;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 4;
					currentTetramino.BlockPositions[0, 1] = 1;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 5;
					currentTetramino.BlockPositions[1, 1] = 1;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 3;
					currentTetramino.BlockPositions[2, 1] = 1;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 3;
					currentTetramino.BlockPositions[3, 1] = 0;
					return currentTetramino.SpawnBlocks(blockArray);
				case TetraminoShape.Z:
					currentTetramino.color = BlockColor.RED;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 4;
					currentTetramino.BlockPositions[0, 1] = 0;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 3;
					currentTetramino.BlockPositions[1, 1] = 0;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 4;
					currentTetramino.BlockPositions[2, 1] = 1;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 5;
					currentTetramino.BlockPositions[3, 1] = 1;
					return currentTetramino.SpawnBlocks(blockArray);
				case TetraminoShape.S:
					currentTetramino.color = BlockColor.GREEN;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 4;
					currentTetramino.BlockPositions[0, 1] = 1;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 3;
					currentTetramino.BlockPositions[1, 1] = 1;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 4;
					currentTetramino.BlockPositions[2, 1] = 0;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 5;
					currentTetramino.BlockPositions[3, 1] = 0;
					return currentTetramino.SpawnBlocks(blockArray);
				case TetraminoShape.T:
					currentTetramino.color = BlockColor.PINK;
					// Block 1
					currentTetramino.BlockPositions[0, 0] = 4;
					currentTetramino.BlockPositions[0, 1] = 1;
					// Block 2
					currentTetramino.BlockPositions[1, 0] = 3;
					currentTetramino.BlockPositions[1, 1] = 1;
					// Block 3
					currentTetramino.BlockPositions[2, 0] = 4;
					currentTetramino.BlockPositions[2, 1] = 0;
					// Block 4
					currentTetramino.BlockPositions[3, 0] = 5;
					currentTetramino.BlockPositions[3, 1] = 1;
					return currentTetramino.SpawnBlocks(blockArray);
			}
			return false;
		}

		/// <summary>
		/// Places blocks on the matrix if the location does not already contain blocks.
		/// </summary>
		/// <param name="blockArray"></param>
		/// <returns>Returns false if unable to place blocks (obstructed)</returns>
		private bool SpawnBlocks(Block[,] blockArray) {
			if (!IsObstructed(blockArray))
			{
				for (int i = 0; i < 4; i++)
				{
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

		private bool IsTilePopulated(Block[,] blockArray, int x, int y) {
			if (x > 9 || y > 19 || x < 0 || y < 0) {
				return true;
			}
			if (blockArray[x, y] != null) {
				return true;
			}
			return false;
		}

		private bool IsObstructed(Block[,] blockArray)
		{
			for (int i = 0; i < 4; i++)
			{
				if (blockArray[BlockPositions[i, 0], BlockPositions[i, 1]] != null)
				{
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

		private bool IsObstructedLeft(Block[,] blockArray)
		{
			for (int i = 0; i < 4; i++)
			{
				if (BlockPositions[i, 0] <= 0)
				{
					return true;
				}
				if (blockArray[BlockPositions[i, 0] - 1, BlockPositions[i, 1]] != null && !IsPositionInTetramino(BlockPositions[i, 0] - 1, BlockPositions[i, 1]))
				{
					return true;
				}
			}
			return false;
		}

		private bool IsObstructedRight(Block[,] blockArray)
		{
			for (int i = 0; i < 4; i++)
			{
				if (BlockPositions[i, 0] >= 9)
				{
					return true;
				}
				if (blockArray[BlockPositions[i, 0] + 1, BlockPositions[i, 1]] != null && !IsPositionInTetramino(BlockPositions[i, 0] + 1, BlockPositions[i, 1]))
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

		public bool MoveLeft(Block[,] blockArray)
		{
			if (!IsObstructedLeft(blockArray))
			{
				for (int i = 0; i < 4; i++)
				{
					blockArray[BlockPositions[i, 0], BlockPositions[i, 1]] = null;
				}
				for (int i = 0; i < 4; i++)
				{
					blockArray[BlockPositions[i, 0] - 1, BlockPositions[i, 1]] = new Block { Color = color };
					BlockPositions[i, 0] -= 1;
				}
				return true;
			}
			return false;
		}

		public bool MoveRight(Block[,] blockArray)
		{
			if (!IsObstructedRight(blockArray))
			{
				RemoveBlocksFromArray(blockArray);
				for (int i = 0; i < 4; i++)
				{
					blockArray[BlockPositions[i, 0] + 1, BlockPositions[i, 1]] = new Block { Color = color };
					BlockPositions[i, 0] += 1;
				}
				return true;
			}
			return false;
		}

		private void RemoveBlocksFromArray(Block[,] blockArray) {
			for (int i = 0; i < 4; i++)
			{
				blockArray[BlockPositions[i, 0], BlockPositions[i, 1]] = null;
			}
		}

		private void AddBlocksToArray(Block[,] blockArray) { 
			for (int i = 0; i < 4; i++)
			{
				blockArray[BlockPositions[i, 0], BlockPositions[i, 1]] = new Block { Color = color };
			}
		}

		public void Rotate(Block[,] blockArray, bool cw)
		{
			int mappingIndex = cw ? rotationState : (rotationState + 3) % 4;
			switch (shape)
			{
				case (TetraminoShape.T):
					MoveBlocks(blockArray, tRotationMappings[mappingIndex], cw);
					break;
				case (TetraminoShape.I):
					MoveBlocks(blockArray, iRotationMappings[mappingIndex], cw);
					break;
				case (TetraminoShape.S):
					MoveBlocks(blockArray, sRotationMappings[mappingIndex], cw);
					break;
				case (TetraminoShape.Z):
					MoveBlocks(blockArray, zRotationMappings[mappingIndex], cw);
					break;
				case (TetraminoShape.L):
					MoveBlocks(blockArray, lRotationMappings[mappingIndex], cw);
					break;
				case (TetraminoShape.J):
					MoveBlocks(blockArray, jRotationMappings[mappingIndex], cw);
					break;
			}
		}

		private void MoveBlocks(Block[,] blockArray, int[,] newRelativePositions, bool cw)
		{
			int[,] offsets = (int[,])newRelativePositions.Clone();
			// Invert vectors if rotating counter-clockwise.
			if (!cw) 
			{
				for (int i = 0; i < offsets.GetLength(0); i++)
				{
					for (int j = 0; j < offsets.GetLength(1); j++)
					{
						offsets[i,j] *= -1;
					}
				}
			}

			// Check if the requested movement is valid (isn't obstructed)
			bool validMovement = true;
			for (int i = 0; i < 4; i++)
			{
				if (IsTilePopulated(blockArray, BlockPositions[i, 0] + offsets[i, 0], BlockPositions[i, 1] + offsets[i, 1]))
				{
					if (!IsPositionInTetramino(BlockPositions[i, 0] + offsets[i, 0], BlockPositions[i, 1] + offsets[i, 1]))
					{
						validMovement = false;
					}
				}
			}

			// If the movement was valid, apply the movement
			if (validMovement)
			{
				RemoveBlocksFromArray(blockArray);
				for (int i = 0; i < 4; i++)
				{
					for (int j = 0; j < 2; j++)
					{
						BlockPositions[i, j] += offsets[i, j];
					}
				}
				AddBlocksToArray(blockArray);
				// Properly update rotation state value
				if (cw)
				{
					rotationState = (rotationState + 1) % 4;
				}
				else 
				{
					rotationState = (rotationState + 3) % 4;
				}
			}
		}
	}
}
