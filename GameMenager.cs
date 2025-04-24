using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using potion_master.Properties;

namespace potion_master
{
    public class GameManager
    {
        public List<Vial> Vials { get; private set; }
        private Stack<Move> moveHistory = new Stack<Move>();
        public int UndosLeft { get; private set; }
        public int Score { get; set; }
        public int BestScore { get; private set; }

        private int segmentsCount;
        private int vialsCount;
        private int emptyVials;

        public GameManager(int segments, int vials, int empty, int undos)
        {
            segmentsCount = segments;
            vialsCount = vials;
            emptyVials = empty;
            UndosLeft = undos;
            LoadBestScore();
            GeneratePuzzle();
        }

        private void LoadBestScore()
        {
            BestScore = Properties.Settings.Default.BestScore;
        }

        private void SaveBestScore()
        {
            Properties.Settings.Default.BestScore = BestScore;
            Properties.Settings.Default.Save();
        }

        public void GeneratePuzzle()
        {
            Vials = new List<Vial>();
            var colors = GenerateColors(vialsCount - emptyVials);

            List<Color> colorPool = new List<Color>();
            foreach (var color in colors)
                colorPool.AddRange(Enumerable.Repeat(color, segmentsCount));

            var rnd = new Random();
            colorPool = colorPool.OrderBy(x => rnd.Next()).ToList();

            for (int i = 0; i < vialsCount; i++)
                Vials.Add(new Vial(segmentsCount));

            int vialIndex = 0;
            foreach (var color in colorPool)
            {
                while (Vials[vialIndex].GetSegments().Count() >= segmentsCount)
                    vialIndex = (vialIndex + 1) % (vialsCount - emptyVials);

                Vials[vialIndex].Push(color);
            }
        }

        private List<Color> GenerateColors(int count)
        {
            List<Color> colors = new List<Color>();
            for (int i = 0; i < count; i++)
            {
                colors.Add(ColorFromHSV((360.0 / count) * i, 0.7, 0.9));
            }
            return colors;
        }

        private Color ColorFromHSV(double hue, double saturation, double value)
        {
            int hi = Convert.ToInt32(Math.Floor(hue / 60)) % 6;
            double f = hue / 60 - Math.Floor(hue / 60);
            value = value * 255;
            int v = Convert.ToInt32(value);
            int p = Convert.ToInt32(value * (1 - saturation));
            int q = Convert.ToInt32(value * (1 - f * saturation));
            int t = Convert.ToInt32(value * (1 - (1 - f) * saturation));

            return hi switch
            {
                0 => Color.FromArgb(255, v, t, p),
                1 => Color.FromArgb(255, q, v, p),
                2 => Color.FromArgb(255, p, v, t),
                3 => Color.FromArgb(255, p, q, v),
                4 => Color.FromArgb(255, t, p, v),
                _ => Color.FromArgb(255, v, p, q),
            };
        }

        public bool CheckWinCondition()
        {
            return Vials.All(vial => vial.IsEmpty || vial.HasSingleColor);
        }

        public void PerformMove(Vial source, Vial target, Color color, int segmentCount)
        {
            if (source.IsEmpty || target.GetSegments().Count() + segmentCount > target.MaxCapacity)
                return;

          
            if (source.Peek() != color)
                return;

   
            if (!target.IsEmpty && target.Peek() != color)
                return;

            for (int i = 0; i < segmentCount; i++)
            {
                if (!source.IsEmpty && source.Peek() == color)
                {
                    target.Push(source.Pop());
                }
                else
                {
                    break; 
                }
            }

            if (segmentCount > 0)
            {
                moveHistory.Push(new Move(target, source, segmentCount));
            }
        }


        public void UndoMove()
        {
            if (UndosLeft > 0 && moveHistory.Any())
            {
                var lastMove = moveHistory.Pop();
                lastMove.Undo();
                UndosLeft--;
            }
        }

        public void AddScore()
        {
            int difficultyMultiplier = GetDifficultyMultiplier();
            int points = difficultyMultiplier * segmentsCount * (vialsCount - emptyVials);
            Score += points;

            if (Score > BestScore)
            {
                BestScore = Score;
                SaveBestScore();
            }
        }

        private int GetDifficultyMultiplier()
        {
            return Properties.Settings.Default.Difficulty switch
            {
                "Easy" => 1,
                "Medium" => 2,
                "Hard" => 3,
                _ => 1
            };
        }
    }

}
