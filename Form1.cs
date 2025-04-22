using System.Windows.Forms;
using System.Drawing;
using System;
using potion_master.Properties;

namespace potion_master
{
    public partial class Form1 : Form
    {
        private GameManager gameManager;
        private VialControl selectedVialControl = null;
        private Label congratulationsLabel;

        public Form1()
        {
            InitializeComponent();
            InitializeGameUI();
            LoadSettings();
            StartNewGame();
        }

        private void InitializeGameUI()
        {
            congratulationsLabel = new Label
            {
                Text = "CONGRATULATIONS!",
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Visible = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Location = new Point(ClientSize.Width - 380, ClientSize.Height - 50)
            };
            Controls.Add(congratulationsLabel);

            // Button Events
            undoButton.Click += undoButton_Click;
            nextPuzzleButton.Click += nextPuzzleButton_Click;

            // Menu Events
            newGameToolStripMenuItem.Click += newGameToolStripMenuItem_Click;
            endGameToolStripMenuItem.Click += endGameToolStripMenuItem_Click;
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            openSettingsToolStripMenuItem.Click += openSettingsToolStripMenuItem_Click;
        }
        private void LoadSettings()
        {
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            var theme = Settings.Default.ColorTheme == "Dark"
                ? ThemePresets.Dark
                : ThemePresets.Light;

            this.BackColor = theme.Background;
            foreach (Control ctrl in this.Controls)
            {
                ApplyThemeToControl(ctrl, theme);
            }
        }

        private void ApplyThemeToControl(Control control, ColorPreset preset)
        {
            if (control is Button)
                control.BackColor = preset.Button;
            else if (control is MenuStrip)
                control.BackColor = preset.Accent;
            else
                control.BackColor = preset.Background;

            control.ForeColor = preset.Text;

            foreach (Control sub in control.Controls)
                ApplyThemeToControl(sub, preset);
        }

        private void StartNewGame()
        {
            string difficulty = Settings.Default.Difficulty;
            int segments = Settings.Default.SegmentsCount;
            int vials = Settings.Default.VialsCount;
            int undos = difficulty switch
            {
                "Easy" => 3,
                "Medium" => 2,
                "Hard" => 1,
                _ => 2
            };
            int empty = difficulty switch
            {
                "Easy" => 3,
                "Medium" => 2,
                "Hard" => 1,
                _ => 2
            };

            gameManager = new GameManager(segments, vials, empty, undos);
            congratulationsLabel.Visible = false;
            nextPuzzleButton.Enabled = false;
            RenderVials();
            UpdateUI();
        }

        private void RenderVials()
        {
            if (gameManager == null || gameManager.Vials == null)
                return;

            panel1.Controls.Clear();

            int vialCount = gameManager.Vials.Count;
            int maxVialsPerRow = 7;

            int panelWidth = panel1.ClientSize.Width;
            int panelHeight = panel1.ClientSize.Height;

            int vialsPerRow = Math.Min(maxVialsPerRow, vialCount);
            int rows = (int)Math.Ceiling((float)vialCount / vialsPerRow);

            // Step 1: Calculate vial height based on number of rows
            int totalVerticalSpacing = panelHeight / 20; // 5% of panel height for top+bottom spacing
            int vSpacing = totalVerticalSpacing / (rows + 1); // space between rows
            int vialHeight = (panelHeight - vSpacing * (rows + 1));
            vialHeight /= rows;

            // Step 2: Calculate vial width based on height (keep proportion, e.g., 1:3 ratio)
            float aspectRatio = 1f / 3f; // Width to height ratio
            int vialWidth = (int)(vialHeight * aspectRatio);

            // Step 3: Calculate horizontal spacing based on vial width
            int totalHSpacing = panelWidth - (vialWidth * vialsPerRow);
            int hSpacing = totalHSpacing / (vialsPerRow + 1);

            // Center grid vertically and horizontally
            int startX = hSpacing;
            int startY = vSpacing;

            for (int i = 0; i < vialCount; i++)
            {
                var vialControl = new VialControl(gameManager.Vials[i]);
                vialControl.Width = vialWidth;
                vialControl.Height = vialHeight;

                int col = i % vialsPerRow;
                int row = i / vialsPerRow;

                vialControl.Left = startX + col * (vialWidth + hSpacing);
                vialControl.Top = startY + row * (vialHeight + vSpacing);

                vialControl.Click += Vial_Click;
                panel1.Controls.Add(vialControl);
            }
        }



        private void Vial_Click(object sender, EventArgs e)
        {
            var clickedVialControl = sender as VialControl;

            if (selectedVialControl == null)
            {
                selectedVialControl = clickedVialControl;
                clickedVialControl.Highlight(true);
            }
            else
            {
                if (clickedVialControl != selectedVialControl)
                    gameManager.PerformMove(selectedVialControl.Vial, clickedVialControl.Vial);

                selectedVialControl.Highlight(false);
                selectedVialControl = null;

                RenderVials();
                UpdateUI();
                CheckWinCondition();
            }
        }

        private void CheckWinCondition()
        {
            if (gameManager.CheckWinCondition())
            {
                congratulationsLabel.Visible = true;
                nextPuzzleButton.Enabled = true;
                gameManager.AddScore();
                UpdateUI();
            }
        }

        private void UpdateUI()
        {
            scoreLabel.Text = $"Score: {gameManager.Score}";
            bestScoreLabel.Text = $"Best Score: {gameManager.BestScore}";
            undoLabel.Text = $"(Left: {gameManager.UndosLeft})";
            undoButton.Enabled = gameManager.UndosLeft > 0;
        }

        private void undoButton_Click(object sender, EventArgs e)
        {
            gameManager.UndoMove();
            RenderVials();
            UpdateUI();
        }

        private void nextPuzzleButton_Click(object sender, EventArgs e)
        {
            gameManager.GeneratePuzzle();
            congratulationsLabel.Visible = false;
            nextPuzzleButton.Enabled = false;
            RenderVials();
            UpdateUI();
        }

        // Menu Events
        private void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void endGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Final Score: {gameManager.Score}", "Game Ended");
            StartNewGame();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void openSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var settingsForm = new SettingsForm();
            if (settingsForm.ShowDialog() == DialogResult.OK)
                StartNewGame();

            ApplyTheme();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadSettings();
            StartNewGame();
        }

        private void VialsPanel_Resize(object sender, EventArgs e)
        {
            RenderVials();  
        }

        private void Form1_Resize(object sender, EventArgs e)
{
    RenderVials();
}
    }
}

