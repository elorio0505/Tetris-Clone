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
			Tetramino.SpawnTetramino(BlockArray);
		}
		private void gameTimer_Tick(object sender, EventArgs e)
		{
			if (!Tetramino.currentTetramino.FallDown(BlockArray))
			{
				// Check for line clears
				for (int i = 0; i < MAX_HEIGHT; i++)
				{
					// Count amount of blocks in a row
					int count = 0;
					for (int j = 0; j < MAX_WIDTH; j++)
					{
						if (BlockArray[j, i] != null)
						{
							count++;
						}
					}
					// If row is full, clear it
					if (count == MAX_WIDTH) { 
						for (int k = 0; k < 10; k++)
						{
							BlockArray[k, i] = null;
						}
					}
					for (int rows = i; rows > -1; rows--) {
						BlockArray[i] = 
					}
				}
				// Spawn next tetramino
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
					if (BlockArray[i, j] != null)
					{
						canvas.DrawImage(Image.FromFile(BlockArray[i, j].GetBlockImagePath()), new Point(i * BLOCK_SIZE, j * BLOCK_SIZE));
					}
				}
			}
		}
		private void GameOver()
		{
			Close();
		}
		private void Form1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.A) {
				Tetramino.currentTetramino.MoveLeft(BlockArray);
			}
			if (e.KeyCode == Keys.D)
			{
				Tetramino.currentTetramino.MoveRight(BlockArray);
			}
			if (e.KeyCode == Keys.E)
			{
				Tetramino.currentTetramino.Rotate(BlockArray, true);
			}
			if (e.KeyCode == Keys.Q)
			{
				Tetramino.currentTetramino.Rotate(BlockArray, false);
			}
			gamePictureBox.Invalidate();
		}
	}
}
