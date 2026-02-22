using System;
using System.Drawing;
using System.Windows.Forms;

namespace kaprkap
{
    public class ScoreForm : Form
    {
        public int Score1 { get; private set; }
        public int Score2 { get; private set; }
        public bool Confirmed { get; private set; }

        private Label lblTeam1;
        private Label lblTeam2;
        private NumericUpDown numScore1;
        private NumericUpDown numScore2;
        private Button btnOk;
        private Button btnCancel;

        public ScoreForm(string team1Name, string team2Name)
        {
            this.Text = "Match Score";
            this.Size = new Size(300, 200);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(30, 30, 50);
            this.ForeColor = Color.White;

            lblTeam1 = new Label() { Text = team1Name, Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            lblTeam2 = new Label() { Text = team2Name, Location = new Point(160, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            numScore1 = new NumericUpDown() { Location = new Point(20, 50), Width = 100, Maximum = 100, Font = new Font("Segoe UI", 12) };
            numScore2 = new NumericUpDown() { Location = new Point(160, 50), Width = 100, Maximum = 100, Font = new Font("Segoe UI", 12) };

            btnOk = new Button() { Text = "Confirm", Location = new Point(50, 100), Width = 80, DialogResult = DialogResult.OK, BackColor = Color.ForestGreen, FlatStyle = FlatStyle.Flat };
            btnCancel = new Button() { Text = "Cancel", Location = new Point(150, 100), Width = 80, DialogResult = DialogResult.Cancel, BackColor = Color.Crimson, FlatStyle = FlatStyle.Flat };

            btnOk.Click += (s, e) => {
                Score1 = (int)numScore1.Value;
                Score2 = (int)numScore2.Value;
                
                if (Score1 < 21 && Score2 < 21)
                {
                    MessageBox.Show("Winner must have at least 21 points!", "Invalid Score", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                if (Score1 == Score2)
                {
                    MessageBox.Show("Scores cannot be equal!", "Draw not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Confirmed = true;
                this.Close();
            };

            this.Controls.Add(lblTeam1);
            this.Controls.Add(lblTeam2);
            this.Controls.Add(numScore1);
            this.Controls.Add(numScore2);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
            
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }
    }
}
