using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace kaprkap
{
    public partial class Form1 : Form
    {
        private List<string> classes = new List<string> {
            "1A", "1B", "1C", "1D", "1E", "2A", "2B", "2C", "2D", "2E",
            "3A", "3B", "3C", "3D", "3E", "4A", "4B", "4C", "4D", "4E"
        };

        private List<Button[]> leftRounds = new List<Button[]>();
        private List<Button[]> rightRounds = new List<Button[]>();
        private Button finalCup;

        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(10, 10, 25);
            this.Text = "UCL Logic Tournament";

            Random rng = new Random();
            classes = classes.OrderBy(x => rng.Next()).ToList();

            BuildStrictBracket();
        }

        private void BuildStrictBracket()
        {
            // Сетка: 10 -> 5 -> 2. (Последние 2 кнопки на каждой стороне - это полуфиналисты)
            int[] counts = { 10, 5, 2 };

            for (int r = 0; r < counts.Length; r++)
            {
                leftRounds.Add(CreateStage(r, counts[r], true));
                rightRounds.Add(CreateStage(r, counts[r], false));
            }

            finalCup = new Button();
            finalCup.Size = new Size(160, 60);
            finalCup.Location = new Point(Screen.PrimaryScreen.Bounds.Width / 2 - 80, 400);
            finalCup.Text = "🏆 FINAL";
            finalCup.FlatStyle = FlatStyle.Flat;
            finalCup.BackColor = Color.DimGray;
            finalCup.ForeColor = Color.White;
            finalCup.Enabled = false; // Заблокирован до конца
            this.Controls.Add(finalCup);
        }

        private Button[] CreateStage(int round, int count, bool isLeft)
        {
            Button[] stage = new Button[count];
            int x = isLeft ? 50 + (round * 160) : Screen.PrimaryScreen.Bounds.Width - 210 - (round * 160);

            for (int i = 0; i < count; i++)
            {
                Button b = new Button();
                b.Size = new Size(110, 32);
                b.Location = new Point(x, 100 + (i * (800 / (count + 1))));
                b.FlatStyle = FlatStyle.Flat;
                b.ForeColor = Color.White;

                if (round == 0)
                {
                    b.Text = isLeft ? classes[i] : classes[i + 10];
                    b.BackColor = Color.MidnightBlue;
                    b.Enabled = true;
                }
                else
                {
                    b.Text = "?";
                    b.BackColor = Color.FromArgb(40, 40, 40);
                    b.Enabled = false; // Кнопка выключена, пока нет пары
                }

                b.Name = (isLeft ? "L" : "R") + "_" + round + "_" + i;
                b.Click += ProcessWinner;
                this.Controls.Add(b);
                stage[i] = b;
            }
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

            // Если это не последний этап на стороне
            if (r < currentSide.Count - 1)
            {
                int nextIdx = idx / 2;
                Button target = currentSide[r + 1][nextIdx];

                target.Text = clicked.Text;
                target.BackColor = Color.RoyalBlue;
                // Красим победителя текущего матча
                clicked.BackColor = Color.DarkGreen;

                // ЛОГИКА БЛОКИРОВКИ:
                // Проверяем, есть ли текст у "соседа" по будущему матчу
                int opponentIdx = (nextIdx % 2 == 0) ? nextIdx + 1 : nextIdx - 1;

                // Если индекс соседа существует в этом раунде
                if (opponentIdx < currentSide[r + 1].Length)
                {
                    Button opponent = currentSide[r + 1][opponentIdx];
                    if (opponent.Text != "?")
                    {
                        // Если оба участника определены, разрешаем играть этот матч
                        target.Enabled = true;
                        opponent.Enabled = true;
                    }
                }
                else
                {
                    // Если у команды нет пары (нечетное количество), она проходит дальше
                    target.Enabled = true;
                }
            }
            else // Переход к финальному кубку
            {
                clicked.BackColor = Color.Gold;
                clicked.ForeColor = Color.Black;

                // Проверяем, готов ли финалист с другой стороны
                bool leftReady = leftRounds.Last().Any(b => b.BackColor == Color.Gold);
                bool rightReady = rightRounds.Last().Any(b => b.BackColor == Color.Gold);

                if (leftReady && rightReady)
                {
                    finalCup.Enabled = true;
                    finalCup.BackColor = Color.OrangeRed;
                    finalCup.Text = "PLAY FINAL";
                    finalCup.Click += (s, ev) => MessageBox.Show("Турнир завершен!");
                }
            }
        }
    }
}