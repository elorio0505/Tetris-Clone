namespace Tetris_Clone
{
	partial class Form1
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			gamePictureBox = new PictureBox();
			gameTimer = new System.Windows.Forms.Timer(components);
			labelScore = new Label();
			((System.ComponentModel.ISupportInitialize)gamePictureBox).BeginInit();
			SuspendLayout();
			// 
			// gamePictureBox
			// 
			gamePictureBox.BackColor = Color.Gray;
			gamePictureBox.Location = new Point(12, 12);
			gamePictureBox.Name = "gamePictureBox";
			gamePictureBox.Size = new Size(160, 320);
			gamePictureBox.TabIndex = 0;
			gamePictureBox.TabStop = false;
			gamePictureBox.Paint += DrawCanvas;
			// 
			// gameTimer
			// 
			gameTimer.Enabled = true;
			gameTimer.Interval = 200;
			gameTimer.Tick += gameTimer_Tick;
			// 
			// labelScore
			// 
			labelScore.AutoSize = true;
			labelScore.Location = new Point(44, 346);
			labelScore.Name = "labelScore";
			labelScore.Size = new Size(101, 20);
			labelScore.TabIndex = 1;
			labelScore.Text = "Score: 000000";
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(187, 386);
			Controls.Add(labelScore);
			Controls.Add(gamePictureBox);
			Name = "Form1";
			Text = "Form1";
			KeyDown += Form1_KeyDown;
			((System.ComponentModel.ISupportInitialize)gamePictureBox).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private PictureBox gamePictureBox;
		private System.Windows.Forms.Timer gameTimer;
		private Label labelScore;
	}
}
