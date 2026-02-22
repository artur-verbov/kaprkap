using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace kaprkap
{
    public class HistoryForm : Form
    {
        private DataGridView gridTournaments;
        private DataGridView gridMatches;
        private Button btnBack;
        private Label lblTitle;

        public HistoryForm()
        {
            this.Text = "Tournament History";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(30, 30, 50);

            lblTitle = new Label();
            lblTitle.Text = "📜 TOURNAMENTS LIST";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gold;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 10);
            this.Controls.Add(lblTitle);

            btnBack = new Button();
            btnBack.Text = "⬅ BACK";
            btnBack.Location = new Point(650, 10);
            btnBack.Size = new Size(100, 30);
            btnBack.Visible = false;
            btnBack.Click += (s, e) => ShowTournaments();
            this.Controls.Add(btnBack);

            // Grid for Tournaments
            gridTournaments = CreateGrid();
            gridTournaments.Columns.Add("Id", "ID");
            gridTournaments.Columns.Add("Winner", "Champion");
            gridTournaments.Columns.Add("Date", "Start Date");
            gridTournaments.CellDoubleClick += GridTournaments_CellDoubleClick;
            this.Controls.Add(gridTournaments);

            // Grid for Matches
            gridMatches = CreateGrid();
            gridMatches.Columns.Add("Team1", "Team 1");
            gridMatches.Columns.Add("Team2", "Team 2");
            gridMatches.Columns.Add("Score", "Score");
            gridMatches.Columns.Add("Winner", "Winner");
            gridMatches.Columns.Add("Date", "Date");
            gridMatches.Visible = false;
            this.Controls.Add(gridMatches);

            ShowTournaments();
        }

        private DataGridView CreateGrid()
        {
            var grid = new DataGridView();
            grid.Location = new Point(20, 50);
            grid.Size = new Size(740, 380);
            grid.BackgroundColor = Color.FromArgb(40, 40, 60);
            grid.BorderStyle = BorderStyle.None;
            
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Dark Theme Styling
            grid.EnableHeadersVisualStyles = false;
            
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 50, 70);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gold;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            
            grid.DefaultCellStyle.BackColor = Color.FromArgb(60, 60, 80);
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.Gold;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.GridColor = Color.FromArgb(80, 80, 100);

            return grid;
        }

        private void ShowTournaments()
        {
            lblTitle.Text = "📜 TOURNAMENTS LIST";
            btnBack.Visible = false;
            gridMatches.Visible = false;
            gridTournaments.Visible = true;
            gridTournaments.Rows.Clear();

            List<string[]> list = DatabaseService.GetTournaments();
            foreach (var t in list)
            {
                gridTournaments.Rows.Add(t[0], t[1], t[2]);
            }
        }

        private void GridTournaments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var cellValue = gridTournaments.Rows[e.RowIndex].Cells[0].Value;
                if (cellValue != null)
                {
                    string? idStr = cellValue.ToString();
                    if (int.TryParse(idStr, out int id))
                    {
                        ShowMatches(id);
                    }
                }
            }
        }

        private void ShowMatches(int tournamentId)
        {
            lblTitle.Text = $"MATCHES (Tournament #{tournamentId})";
            btnBack.Visible = true;
            gridTournaments.Visible = false;
            gridMatches.Visible = true;
            gridMatches.Rows.Clear();

            List<string[]> history = DatabaseService.GetMatchesForTournament(tournamentId);
            foreach (var record in history)
            {
                string score = $"{record[2]} - {record[3]}";
                gridMatches.Rows.Add(record[0], record[1], score, record[4], record[5]);
            }
        }
    }
}
