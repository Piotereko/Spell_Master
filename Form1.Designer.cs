namespace potion_master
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
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            gameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            newGameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            endGameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            openSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            undoButton = new System.Windows.Forms.Button();
            nextPuzzleButton = new System.Windows.Forms.Button();
            scoreLabel = new System.Windows.Forms.Label();
            bestScoreLabel = new System.Windows.Forms.Label();
            undoLabel = new System.Windows.Forms.Label();
            panel1 = new System.Windows.Forms.Panel();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { gameToolStripMenuItem, settingsToolStripMenuItem });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(782, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // gameToolStripMenuItem
            // 
            gameToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { newGameToolStripMenuItem, endGameToolStripMenuItem, exitToolStripMenuItem });
            gameToolStripMenuItem.Name = "gameToolStripMenuItem";
            gameToolStripMenuItem.Size = new System.Drawing.Size(62, 24);
            gameToolStripMenuItem.Text = "Game";
            // 
            // newGameToolStripMenuItem
            // 
            newGameToolStripMenuItem.Name = "newGameToolStripMenuItem";
            newGameToolStripMenuItem.Size = new System.Drawing.Size(165, 26);
            newGameToolStripMenuItem.Text = "New Game";
            // 
            // endGameToolStripMenuItem
            // 
            endGameToolStripMenuItem.Name = "endGameToolStripMenuItem";
            endGameToolStripMenuItem.Size = new System.Drawing.Size(165, 26);
            endGameToolStripMenuItem.Text = "End Game";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new System.Drawing.Size(165, 26);
            exitToolStripMenuItem.Text = "Exit";
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { openSettingsToolStripMenuItem });
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new System.Drawing.Size(76, 24);
            settingsToolStripMenuItem.Text = "Settings";
            // 
            // openSettingsToolStripMenuItem
            // 
            openSettingsToolStripMenuItem.Name = "openSettingsToolStripMenuItem";
            openSettingsToolStripMenuItem.Size = new System.Drawing.Size(194, 26);
            openSettingsToolStripMenuItem.Text = "Open Settings...";
            // 
            // undoButton
            // 
            undoButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            undoButton.AutoEllipsis = true;
            undoButton.Location = new System.Drawing.Point(12, 401);
            undoButton.Name = "undoButton";
            undoButton.Size = new System.Drawing.Size(94, 29);
            undoButton.TabIndex = 1;
            undoButton.Text = "Undo";
            undoButton.UseVisualStyleBackColor = true;
            // 
            // nextPuzzleButton
            // 
            nextPuzzleButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            nextPuzzleButton.AutoEllipsis = true;
            nextPuzzleButton.Location = new System.Drawing.Point(676, 401);
            nextPuzzleButton.Name = "nextPuzzleButton";
            nextPuzzleButton.Size = new System.Drawing.Size(94, 29);
            nextPuzzleButton.TabIndex = 2;
            nextPuzzleButton.Text = "Next Puzzle";
            nextPuzzleButton.UseVisualStyleBackColor = true;
            // 
            // scoreLabel
            // 
            scoreLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            scoreLabel.AutoEllipsis = true;
            scoreLabel.AutoSize = true;
            scoreLabel.Location = new System.Drawing.Point(112, 398);
            scoreLabel.Name = "scoreLabel";
            scoreLabel.Size = new System.Drawing.Size(49, 20);
            scoreLabel.TabIndex = 4;
            scoreLabel.Text = "Score:";
            // 
            // bestScoreLabel
            // 
            bestScoreLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            bestScoreLabel.AutoEllipsis = true;
            bestScoreLabel.AutoSize = true;
            bestScoreLabel.Location = new System.Drawing.Point(112, 424);
            bestScoreLabel.Name = "bestScoreLabel";
            bestScoreLabel.Size = new System.Drawing.Size(81, 20);
            bestScoreLabel.TabIndex = 5;
            bestScoreLabel.Text = "Best Score:";
            // 
            // undoLabel
            // 
            undoLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            undoLabel.AutoEllipsis = true;
            undoLabel.AutoSize = true;
            undoLabel.Location = new System.Drawing.Point(34, 433);
            undoLabel.Name = "undoLabel";
            undoLabel.Size = new System.Drawing.Size(47, 20);
            undoLabel.TabIndex = 6;
            undoLabel.Text = "(Left:)";
            // 
            // panel1
            // 
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(0, 28);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(782, 364);
            panel1.TabIndex = 7;
            this.Resize += Form1_Resize;
            panel1.Resize += VialsPanel_Resize;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(782, 453);
            Controls.Add(panel1);
            Controls.Add(undoLabel);
            Controls.Add(bestScoreLabel);
            Controls.Add(scoreLabel);
            Controls.Add(nextPuzzleButton);
            Controls.Add(undoButton);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new System.Drawing.Size(500, 300);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem gameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newGameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem endGameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openSettingsToolStripMenuItem;
        private System.Windows.Forms.Button undoButton;
        private System.Windows.Forms.Button nextPuzzleButton;
        private System.Windows.Forms.Label scoreLabel;
        private System.Windows.Forms.Label bestScoreLabel;
        private System.Windows.Forms.Label undoLabel;
        private System.Windows.Forms.Panel panel1;
    }
}
