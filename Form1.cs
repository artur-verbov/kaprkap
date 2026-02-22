using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace kaprkap
{
    public partial class Form1 : Form
    {
        private List<string> classes = new List<string>();
        private List<Button[]> leftRounds = new List<Button[]>();
        private List<Button[]> rightRounds = new List<Button[]>();
        private List<Label[]> leftScores = new List<Label[]>();
        private List<Label[]> rightScores = new List<Label[]>();
        
        private Button finalCup;
        private Button resetButton;
        private int currentTournamentId;

        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(20, 20, 40);
            this.Text = "UCL Logic Tournament";
            this.DoubleBuffered = true;
            this.Paint += Form1_Paint;

            Label titleLabel = new Label();
            titleLabel.Text = "🏆 CHAMPIONS LEAGUE 🏆";
            titleLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            titleLabel.ForeColor = Color.Gold;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(Screen.PrimaryScreen.Bounds.Width / 2 - 200, 10);
            this.Controls.Add(titleLabel);

            LoadTeamsAndInit();
            
            resetButton = new Button();
            resetButton.Size = new Size(120, 40);
            resetButton.Location = new Point(Screen.PrimaryScreen.Bounds.Width / 2 - 60, 50);
            resetButton.Text = "🔄 RESET";
            resetButton.FlatStyle = FlatStyle.Flat;
            resetButton.BackColor = Color.Crimson;
            resetButton.ForeColor = Color.White;
            resetButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            resetButton.Click += (s, e) => {
                DatabaseService.ResetScores();
                LoadTeamsAndInit();
                this.Invalidate(); 
            };
            this.Controls.Add(resetButton);

            Button historyButton = new Button();
            historyButton.Size = new Size(120, 40);
            historyButton.Location = new Point(Screen.PrimaryScreen.Bounds.Width / 2 - 60, 100);
            historyButton.Text = "📜 HISTORY";
            historyButton.FlatStyle = FlatStyle.Flat;
            historyButton.BackColor = Color.DarkSlateBlue;
            historyButton.ForeColor = Color.White;
            historyButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            historyButton.Click += (s, e) => {
                using (var hForm = new HistoryForm())
                {
                    hForm.ShowDialog();
                }
            };
            this.Controls.Add(historyButton);
        }

        private void LoadTeamsAndInit()
        {
            foreach (var round in leftRounds) foreach (var btn in round) this.Controls.Remove(btn);
            foreach (var round in rightRounds) foreach (var btn in round) this.Controls.Remove(btn);
            foreach (var round in leftScores) foreach (var lbl in round) this.Controls.Remove(lbl);
            foreach (var round in rightScores) foreach (var lbl in round) this.Controls.Remove(lbl);
            
            if (finalCup != null) this.Controls.Remove(finalCup);
            
            leftRounds.Clear();
            rightRounds.Clear();
            leftScores.Clear();
            rightScores.Clear();

            classes = DatabaseService.GetTeams();
            
            // Create new tournament context
            currentTournamentId = DatabaseService.CreateTournament();
            
            while (classes.Count < 20)
            {
                classes.Add("Team " + (classes.Count + 1));
            }

            Random rng = new Random();
            classes = classes.OrderBy(x => rng.Next()).ToList();

            BuildStrictBracket();
        }

        private void BuildStrictBracket()
        {
            // Grid: 10 -> 5 -> 3 -> 1 (Side Winner)
            int[] counts = { 10, 5, 3, 1 };

            for (int r = 0; r < counts.Length; r++)
            {
                leftRounds.Add(CreateStage(r, counts[r], true));
                rightRounds.Add(CreateStage(r, counts[r], false));
            }

            finalCup = new Button();
            finalCup.Size = new Size(200, 80);
            finalCup.Location = new Point(Screen.PrimaryScreen.Bounds.Width / 2 - 100, 450);
            finalCup.Text = "🏆 FINAL";
            finalCup.FlatStyle = FlatStyle.Flat;
            finalCup.BackColor = Color.DimGray;
            finalCup.ForeColor = Color.White;
            finalCup.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            finalCup.Enabled = false; 
            finalCup.FlatAppearance.BorderSize = 0;
            this.Controls.Add(finalCup);
        }

        private Button[] CreateStage(int round, int count, bool isLeft)
        {
            Button[] stage = new Button[count];
            Label[] scoreLabels = new Label[count];
            
            int x = isLeft ? 50 + (round * 200) : Screen.PrimaryScreen.Bounds.Width - 250 - (round * 200);
            
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;
            int totalHeight = 800;
            int startY = 150;
            int spacing = totalHeight / (count + 1);

            for (int i = 0; i < count; i++)
            {
                Button b = new Button();
                b.Size = new Size(140, 40);
                int y = startY + (i * spacing) + (spacing / 2);
                b.Location = new Point(x, y);
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = Color.Gray;
                b.ForeColor = Color.White;
                b.Font = new Font("Segoe UI", 9, FontStyle.Regular);

                Label lblScore = new Label();
                lblScore.Size = new Size(140, 20);
                lblScore.Location = new Point(x, y + 42);
                lblScore.ForeColor = Color.Yellow;
                lblScore.TextAlign = ContentAlignment.MiddleCenter;
                lblScore.Text = "Score: 0";
                lblScore.Font = new Font("Segoe UI", 8);
                this.Controls.Add(lblScore);
                scoreLabels[i] = lblScore;

                if (round == 0)
                {
                    b.Text = isLeft ? classes[i] : classes[i + 10];
                    b.BackColor = Color.FromArgb(0, 50, 100); 
                    b.Enabled = true;
                    // Initial Score from DB (usually 0 after reset)
                    int score = DatabaseService.GetScore(b.Text);
                    lblScore.Text = "Score: " + score;
                }
                else
                {
                    b.Text = "?";
                    b.BackColor = Color.FromArgb(40, 40, 40);
                    b.Enabled = false; 
                    lblScore.Visible = false;
                }

                b.Name = (isLeft ? "L" : "R") + "_" + round + "_" + i;
                b.Click += ProcessWinner;
                this.Controls.Add(b);
                stage[i] = b;
            }

            if (isLeft) leftScores.Add(scoreLabels); else rightScores.Add(scoreLabels);
            
            return stage;
        }

        private void ProcessWinner(object sender, EventArgs e)
        {
            Button clicked = (Button)sender;
            if (clicked.Text == "?") return;

            string[] id = clicked.Name.Split('_');
            bool isLeft = id[0] == "L";
            int r = int.Parse(id[1]);
            int idx = int.Parse(id[2]);

            var currentSide = isLeft ? leftRounds : rightRounds;
            var currentScores = isLeft ? leftScores : rightScores;

                if (r == 2)
                {
                     bool allPresent = currentSide[r].All(b => b.Text != "?");
                     if (!allPresent) return;

                     var teams = new List<(Button btn, int score, int index)>();
                     for(int i=0; i<3; i++)
                     {
                         int s = DatabaseService.GetScore(currentSide[r][i].Text);
                         teams.Add((currentSide[r][i], s, i));
                     }

                     var sorted = teams.OrderByDescending(t => t.score).ToList();
                     var eliminated = sorted.Last();
                     eliminated.btn.Enabled = false;
                     eliminated.btn.BackColor = Color.DarkRed;

                     if (clicked == eliminated.btn)
                     {
                         MessageBox.Show($"Team {clicked.Text} is eliminated due to lowest score ({eliminated.score}).", "Elimination");
                         return;
                     }

                     var opponent = sorted.First(t => t.btn != clicked && t.btn != eliminated.btn);
                     using (var scoreForm = new ScoreForm(clicked.Text, opponent.btn.Text))
                     {
                        if (scoreForm.ShowDialog() == DialogResult.OK)
                        {
                             if (scoreForm.Score1 <= scoreForm.Score2)
                             {
                                 MessageBox.Show("The team you clicked must be the winner (>= 21 and higher score)!", "Invalid Score");
                                 return;
                             }

                             DatabaseService.UpdateScore(clicked.Text, scoreForm.Score1, scoreForm.Score2);
                             DatabaseService.UpdateScore(opponent.btn.Text, scoreForm.Score2, scoreForm.Score1);
                             
                             DatabaseService.AddMatchRecord(currentTournamentId, clicked.Text, opponent.btn.Text, scoreForm.Score1, scoreForm.Score2, clicked.Text);
                             
                             // Visual update for clicked (winner)
                             clicked.BackColor = Color.ForestGreen;
                             // Opponent lost
                             opponent.btn.BackColor = Color.Gray;

                             // Move Winner to Round 3 (Slot 0) - This is the Final Side Winner
                             if (r + 1 < currentSide.Count)
                             {
                                 Button nextRoundBtn = currentSide[r+1][0];
                                 nextRoundBtn.Text = clicked.Text;
                                 nextRoundBtn.BackColor = Color.Gold;
                                 nextRoundBtn.Enabled = true; 
                                 
                                 currentScores[r+1][0].Visible = true;
                                 currentScores[r+1][0].Text = "Score: " + DatabaseService.GetScore(clicked.Text);
                             }
                             CheckFinalReady();
                        }
                     }
                     return;
                }

            // STANDARD LOGIC (Round 0 -> 1, Round 1 -> 2)
            if (r < currentSide.Count - 1)
            {
                int nextIdx = idx / 2;
                // Mapping logic adjustment for 5 -> 3
                // Round 0 (10) -> Round 1 (5): 0,1->0; 2,3->1; 4,5->2; 6,7->3; 8,9->4. Standard.
                // Round 1 (5) -> Round 2 (3): 0,1->0; 2,3->1; 4->2. Standard integer division.
                
                if (nextIdx >= currentSide[r + 1].Length) return;

                Button target = currentSide[r + 1][nextIdx];
                Label targetScore = currentScores[r + 1][nextIdx];

                // Find opponent
                int opponentIdx = (idx % 2 == 0) ? idx + 1 : idx - 1;
                Button opponent = null;
                if (opponentIdx < currentSide[r].Length) opponent = currentSide[r][opponentIdx];

                // If opponent exists and is ready
                if (opponent != null && opponent.Text != "?")
                {
                     // Play Match
                     using (var scoreForm = new ScoreForm(clicked.Text, opponent.Text))
                     {
                        if (scoreForm.ShowDialog() == DialogResult.OK)
                        {
                            // Validate winner matches clicked? No, user enters score, we detect winner.
                            // But the logic is "Click the winner".
                            // So we assume user clicked the one who WON.
                            // But user might enter scores where the other won.
                            // Let's force the logic: User clicks the WINNER.
                            // ScoreForm should probably just ask "Score for [Clicked]" and "Score for [Opponent]".
                            // And enforce Score1 > Score2?
                            // Or just accept scores and see who won. If mismatch, warn?
                            
                            if (scoreForm.Score1 <= scoreForm.Score2)
                            {
                                MessageBox.Show("The team you clicked must be the winner (>= 21 and higher score)!", "Invalid Score");
                                return;
                            }
                            
                            DatabaseService.UpdateScore(clicked.Text, scoreForm.Score1, scoreForm.Score2);
                            DatabaseService.UpdateScore(opponent.Text, scoreForm.Score2, scoreForm.Score1);
                            
                            DatabaseService.AddMatchRecord(currentTournamentId, clicked.Text, opponent.Text, scoreForm.Score1, scoreForm.Score2, clicked.Text);
                            
                            // Visuals
                            clicked.BackColor = Color.ForestGreen;
                            opponent.BackColor = Color.Gray;
                            clicked.Enabled = false; // Match done
                            opponent.Enabled = false; 
                            
                            // Advance Winner
                            target.Text = clicked.Text;
                            target.BackColor = Color.RoyalBlue;
                            target.Enabled = true;
                            targetScore.Visible = true;
                            targetScore.Text = "Score: " + DatabaseService.GetScore(clicked.Text);
                            
                            // Update labels for current round too
                            currentScores[r][idx].Text = "Score: " + DatabaseService.GetScore(clicked.Text);
                            currentScores[r][opponentIdx].Text = "Score: " + DatabaseService.GetScore(opponent.Text);
                            
                            // Check for Round 2 "3-team" trigger
                            if (r + 1 == 2)
                            {
                                // If we just filled a slot in Round 2, check if all 3 are filled
                                bool allFilled = currentSide[r+1].All(b => b.Text != "?");
                                if (allFilled)
                                {
                                    // Highlight that Elimination Phase is ready
                                    MessageBox.Show("Stage Complete! 3 Teams remain. The team with lowest score will be eliminated.", "Attention");
                                }
                            }
                        }
                     }
                }
                else if (opponent == null || opponentIdx >= currentSide[r].Length)
                {
                    // BYE (No opponent)
                    // Auto advance
                    target.Text = clicked.Text;
                    target.BackColor = Color.RoyalBlue;
                    target.Enabled = true;
                    targetScore.Visible = true;
                    targetScore.Text = "Score: " + DatabaseService.GetScore(clicked.Text);
                    
                    clicked.BackColor = Color.ForestGreen;
                    clicked.Enabled = false;
                }
            }
        }
        
        private void CheckFinalReady()
        {
            // Check if both sides have a winner in the last round (which is Round 3, index 3)
            if (leftRounds.Count <= 3 || rightRounds.Count <= 3) return;
            
            Button leftWinner = leftRounds[3][0];
            Button rightWinner = rightRounds[3][0];
            
            if (leftWinner.Text != "?" && rightWinner.Text != "?")
            {
                finalCup.Enabled = true;
                finalCup.BackColor = Color.OrangeRed;
                finalCup.Text = "PLAY FINAL";
                finalCup.Click -= FinalCup_Click; 
                finalCup.Click += FinalCup_Click;
            }
        }

        private void FinalCup_Click(object sender, EventArgs e)
        {
             Button leftWinner = leftRounds[3][0];
             Button rightWinner = rightRounds[3][0];
             
             using (var scoreForm = new ScoreForm(leftWinner.Text, rightWinner.Text))
             {
                 if (scoreForm.ShowDialog() == DialogResult.OK)
                 {
                     int s1 = scoreForm.Score1;
                     int s2 = scoreForm.Score2;
                     
                     DatabaseService.UpdateScore(leftWinner.Text, s1, s2);
                     DatabaseService.UpdateScore(rightWinner.Text, s2, s1);
                     
                     string winnerName = s1 > s2 ? leftWinner.Text : rightWinner.Text;
                     DatabaseService.AddMatchRecord(currentTournamentId, leftWinner.Text, rightWinner.Text, s1, s2, winnerName);
                     DatabaseService.UpdateTournamentWinner(currentTournamentId, winnerName);
                     
                     MessageBox.Show($"Tournament Champion: {winnerName}!\nFinal Score: {s1} - {s2}", "CONGRATULATIONS!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     finalCup.BackColor = Color.Gold;
                     finalCup.ForeColor = Color.Black;
                     finalCup.Text = "WINNER:\n" + winnerName;
                 }
             }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Color.Gray, 2))
            {
                DrawSideLines(e.Graphics, pen, leftRounds, true);
                DrawSideLines(e.Graphics, pen, rightRounds, false);
                
                // Draw lines to final cup
                if (leftRounds.Count > 3 && rightRounds.Count > 3)
                {
                    Button l = leftRounds[3][0];
                    Button r = rightRounds[3][0];
                    
                    pen.Color = (l.BackColor == Color.Gold) ? Color.Gold : Color.Gray;
                    e.Graphics.DrawLine(pen, l.Right, l.Top + l.Height / 2, finalCup.Left, finalCup.Top + finalCup.Height / 2);
                    
                    pen.Color = (r.BackColor == Color.Gold) ? Color.Gold : Color.Gray;
                    e.Graphics.DrawLine(pen, r.Left, r.Top + r.Height / 2, finalCup.Right, finalCup.Top + finalCup.Height / 2);
                }
            }
        }

        private void DrawSideLines(Graphics g, Pen pen, List<Button[]> rounds, bool isLeft)
        {
            for (int r = 0; r < rounds.Count - 1; r++)
            {
                // Special handling for Round 2 -> 3 (3 teams to 1)
                // We don't draw standard tree lines here because it's a "Top 2 play" logic
                if (r == 2) continue; 

                Button[] currentRound = rounds[r];
                Button[] nextRound = rounds[r + 1];

                for (int i = 0; i < currentRound.Length; i++)
                {
                    Button start = currentRound[i];
                    int nextIdx = i / 2;
                    if (nextIdx < nextRound.Length)
                    {
                        Button end = nextRound[nextIdx];
                        
                        if (start.BackColor == Color.ForestGreen || start.BackColor == Color.Gold)
                            pen.Color = Color.ForestGreen;
                        else
                            pen.Color = Color.Gray;

                        Point p1, p2;
                        if (isLeft)
                        {
                             p1 = new Point(start.Right, start.Top + start.Height / 2);
                             p2 = new Point(end.Left, end.Top + end.Height / 2);
                        }
                        else
                        {
                             p1 = new Point(start.Left, start.Top + start.Height / 2);
                             p2 = new Point(end.Right, end.Top + end.Height / 2);
                        }
                        
                         Point mid = new Point((p1.X + p2.X) / 2, p1.Y);
                         Point mid2 = new Point((p1.X + p2.X) / 2, p2.Y);
                         g.DrawLine(pen, p1, mid);
                         g.DrawLine(pen, mid, mid2);
                         g.DrawLine(pen, mid2, p2);
                    }
                }
            }
        }
    }
}
