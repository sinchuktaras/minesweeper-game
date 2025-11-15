using System;
using System.Drawing;
using System.Windows.Forms;

public class MinesweeperGame : Form
{
    private int rows = 9;
    private int cols = 9;
    private int mineCount = 10;
    private int cellSize = 40;
    private Button[,] buttons;
    private bool[,] mines;
    private bool[,] revealed;
    private bool[,] flagged;
    private bool gameOver;
    private bool firstClick = true;
    private Label statusLabel;
    private Label mineCountLabel;
    private Button resetButton;

    public MinesweeperGame()
    {
        InitializeUI();
        InitializeGame();
    }

    private void InitializeUI()
    {
        this.Text = "Сапер";
        this.ClientSize = new Size(cols * cellSize + 20, rows * cellSize + 100);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;

        // Панель статусу
        Panel topPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = Color.LightGray
        };

        mineCountLabel = new Label
        {
            Text = $"Міни: {mineCount}",
            Location = new Point(10, 10),
            AutoSize = true,
            Font = new Font("Arial", 12, FontStyle.Bold)
        };

        resetButton = new Button
        {
            Text = "🔄 Нова гра",
            Location = new Point(cols * cellSize / 2 - 50, 10),
            Size = new Size(100, 40),
            Font = new Font("Arial", 10, FontStyle.Bold)
        };
        resetButton.Click += (s, e) => ResetGame();

        statusLabel = new Label
        {
            Text = "Почніть гру!",
            Location = new Point(cols * cellSize - 120, 10),
            AutoSize = true,
            Font = new Font("Arial", 10)
        };

        topPanel.Controls.Add(mineCountLabel);
        topPanel.Controls.Add(resetButton);
        topPanel.Controls.Add(statusLabel);
        this.Controls.Add(topPanel);

        // Панель з кнопками
        Panel gamePanel = new Panel
        {
            Location = new Point(10, 70),
            Size = new Size(cols * cellSize, rows * cellSize),
            BackColor = Color.Gray
        };

        buttons = new Button[rows, cols];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Button btn = new Button
                {
                    Size = new Size(cellSize - 2, cellSize - 2),
                    Location = new Point(j * cellSize, i * cellSize),
                    Font = new Font("Arial", 12, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.LightGray,
                    Tag = new Point(i, j)
                };
                btn.FlatAppearance.BorderColor = Color.Gray;
                btn.MouseDown += Button_MouseDown;
                buttons[i, j] = btn;
                gamePanel.Controls.Add(btn);
            }
        }

        this.Controls.Add(gamePanel);
    }

    private void InitializeGame()
    {
        mines = new bool[rows, cols];
        revealed = new bool[rows, cols];
        flagged = new bool[rows, cols];
        gameOver = false;
        firstClick = true;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                buttons[i, j].Text = "";
                buttons[i, j].BackColor = Color.LightGray;
                buttons[i, j].Enabled = true;
            }
        }

        statusLabel.Text = "Грайте!";
        mineCountLabel.Text = $"Міни: {mineCount}";
    }

    private void PlaceMines(int excludeRow, int excludeCol)
    {
        Random rand = new Random();
        int placed = 0;

        while (placed < mineCount)
        {
            int r = rand.Next(rows);
            int c = rand.Next(cols);

            // Не ставимо міну на першу клітинку та навколо неї
            if (!mines[r, c] && !(Math.Abs(r - excludeRow) <= 1 && Math.Abs(c - excludeCol) <= 1))
            {
                mines[r, c] = true;
                placed++;
            }
        }
    }

    private void Button_MouseDown(object sender, MouseEventArgs e)
    {
        if (gameOver) return;

        Button btn = (Button)sender;
        Point pos = (Point)btn.Tag;
        int row = pos.X;
        int col = pos.Y;

        if (e.Button == MouseButtons.Left && !flagged[row, col])
        {
            if (firstClick)
            {
                PlaceMines(row, col);
                firstClick = false;
            }
            RevealCell(row, col);
        }
        else if (e.Button == MouseButtons.Right)
        {
            ToggleFlag(row, col);
        }
    }

    private void RevealCell(int row, int col)
    {
        if (row < 0 || row >= rows || col < 0 || col >= cols) return;
        if (revealed[row, col] || flagged[row, col]) return;

        revealed[row, col] = true;
        buttons[row, col].Enabled = false;

        if (mines[row, col])
        {
            GameOver(false);
            return;
        }

        int adjacentMines = CountAdjacentMines(row, col);

        if (adjacentMines > 0)
        {
            buttons[row, col].Text = adjacentMines.ToString();
            buttons[row, col].BackColor = Color.White;
            buttons[row, col].ForeColor = GetNumberColor(adjacentMines);
        }
        else
        {
            buttons[row, col].BackColor = Color.White;

            // Відкриваємо сусідні клітинки
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    RevealCell(row + i, col + j);
                }
            }
        }

        CheckWin();
    }

    private int CountAdjacentMines(int row, int col)
    {
        int count = 0;
        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                int newRow = row + i;
                int newCol = col + j;
                if (newRow >= 0 && newRow < rows && newCol >= 0 && newCol < cols)
                {
                    if (mines[newRow, newCol]) count++;
                }
            }
        }
        return count;
    }

    private Color GetNumberColor(int number)
    {
        switch (number)
        {
            case 1: return Color.Blue;
            case 2: return Color.Green;
            case 3: return Color.Red;
            case 4: return Color.DarkBlue;
            case 5: return Color.DarkRed;
            case 6: return Color.Cyan;
            case 7: return Color.Black;
            case 8: return Color.Gray;
            default: return Color.Black;
        }
    }

    private void ToggleFlag(int row, int col)
    {
        if (revealed[row, col]) return;

        flagged[row, col] = !flagged[row, col];
        buttons[row, col].Text = flagged[row, col] ? "🚩" : "";

        int flagCount = 0;
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                if (flagged[i, j]) flagCount++;

        mineCountLabel.Text = $"Міни: {mineCount - flagCount}";
    }

    private void CheckWin()
    {
        int revealedCount = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (revealed[i, j]) revealedCount++;
            }
        }

        if (revealedCount == rows * cols - mineCount)
        {
            GameOver(true);
        }
    }

    private void GameOver(bool won)
    {
        gameOver = true;

        // Показати всі міни
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (mines[i, j])
                {
                    buttons[i, j].Text = "💣";
                    buttons[i, j].BackColor = won ? Color.LightGreen : Color.Red;
                }
                buttons[i, j].Enabled = false;
            }
        }

        statusLabel.Text = won ? "Ви виграли! 🎉" : "Програш 💥";
        statusLabel.ForeColor = won ? Color.Green : Color.Red;

        MessageBox.Show(
            won ? "Вітаємо! Ви виграли!" : "На жаль, ви підірвалися на міні!",
            "Гра закінчена",
            MessageBoxButtons.OK,
            won ? MessageBoxIcon.Information : MessageBoxIcon.Error
        );
    }

    private void ResetGame()
    {
        InitializeGame();
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MinesweeperGame());
    }
}
