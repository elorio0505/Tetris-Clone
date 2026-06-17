using System;
using System.Collections.Generic;
using System.Text;

namespace Tetris_Clone
{
	internal class Block
	{
		// Paths to block images
		private const string BLUE_BLOCK_PATH = "C:\\Users\\elori\\Documents\\.NET Projects\\Tetris Clone\\images\\BlueBlock.png";
		private const string ORANGE_BLOCK_PATH = "C:\\Users\\elori\\Documents\\.NET Projects\\Tetris Clone\\images\\OrangeBlock.png";
		private const string PINK_BLOCK_PATH = "C:\\Users\\elori\\Documents\\.NET Projects\\Tetris Clone\\images\\PinkBlock.png";
		private const string DARK_BLUE_BLOCK_PATH = "C:\\Users\\elori\\Documents\\.NET Projects\\Tetris Clone\\images\\DarkBlueBlock.png";
		private const string GREEN_BLOCK_PATH = "C:\\Users\\elori\\Documents\\.NET Projects\\Tetris Clone\\images\\GreenBlock.png";
		private const string RED_BLOCK_PATH = "C:\\Users\\elori\\Documents\\.NET Projects\\Tetris Clone\\images\\RedBlock.png";
		private const string YELLOW_BLOCK_PATH = "C:\\Users\\elori\\Documents\\.NET Projects\\Tetris Clone\\images\\YellowBlock.png";

		public BlockColor Color { get; set; }

		public Block() {
			Color = BlockColor.YELLOW;
		}


		/// <summary>
		/// Returns the image path corresponding to this block's color.
		/// </summary>
		/// <returns>A string containing the image path of this block.</returns>
		public string GetBlockImagePath()
		{
			switch (Color)
			{
				case BlockColor.BLUE:
					return BLUE_BLOCK_PATH;
				case BlockColor.DARKBLUE:
					return DARK_BLUE_BLOCK_PATH;
				case BlockColor.GREEN:
					return GREEN_BLOCK_PATH;
				case BlockColor.ORANGE:
					return ORANGE_BLOCK_PATH;
				case BlockColor.PINK:
					return PINK_BLOCK_PATH;
				case BlockColor.RED:
					return RED_BLOCK_PATH;
				case BlockColor.YELLOW:
					return YELLOW_BLOCK_PATH;
				default:
					return null;
			}
		}
	}
}
