using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace Tetris_Clone
{
	public partial class Form1 : Form
	{
		Random rand = new Random();

		// Constants
		private const int BLOCK_SIZE = 16;
		private const int MAX_WIDTH = 10;
		private const int MAX_HEIGHT = 20;

		// Game Array
		private Block[,] BlockArray = new Block[10, 20];

		public Form1()
		{
			System.Diagnostics.Debug.WriteLine("Initializing.");
			InitializeComponent();
			//// Screen fill test
			//// Iterate through columns
			//for (int i = 0; i < MAX_WIDTH; i++)
			//{
			//	// Iterate through rows
			//	for (int j = 0; j < MAX_HEIGHT; j++)
			//	{
			//		BlockArray[i, j] = new Block { Color = GetRandomBlockColor() };
			//	}
			//}
			Tetramino.SpawnTetramino(BlockArray);
			//Tetramino.SpawnTetramino(BlockArray, TetraminoShape.I);
		}

		private void gameTimer_Tick(object sender, EventArgs e)
		{
			if (!Tetramino.currentTetramino.FallDown(BlockArray)) {
				if (!Tetramino.SpawnTetramino(BlockArray))
				{
					GameOver();
				}
			}
			gamePictureBox.Invalidate();
		}

		private void DrawCanvas(object sender, PaintEventArgs e)
		{
			Graphics canvas = e.Graphics;
			for (int i = 0; i < MAX_WIDTH; i++)
			{
				for (int j = 0; j < MAX_HEIGHT; j++)
				{
					if (BlockArray[i,j] != null)
					{
						canvas.DrawImage(Image.FromFile(BlockArray[i, j].GetBlockImagePath()), new Point(i * BLOCK_SIZE, j * BLOCK_SIZE));
					}
				}
			}
		}

		/// <summary>
		/// Returns a random block color from the available options given by the enum BlockColor. Useful for debugging / testing.
		/// </summary>
		/// <returns>A random value of the enum BlockColor</returns>
		private BlockColor GetRandomBlockColor()
		{
			List<BlockColor> colors = new List<BlockColor>() {
				BlockColor.BLUE,
				BlockColor.DARKBLUE,
				BlockColor.GREEN,
				BlockColor.ORANGE,
				BlockColor.PINK,
				BlockColor.RED,
				BlockColor.YELLOW
			};
			return rand.GetItems(colors.ToArray(), 1)[0];
		}

		private void GameOver()
		{
			Close();
		}
	}
}
