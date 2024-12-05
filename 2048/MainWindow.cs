using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2048
{
    public partial class MainWindow : Form
    {
        // Массив для хранения значений на поле
        private Label[,] cells = new Label[4, 4];
        private Random random = new Random();
        private int score = 0;

        public MainWindow()
        {
            InitializeComponent();
            InitializeGameBoard();
            LabelScore.Text = "Счёт: 0";
        }

        // Инициализация игрового поля
        private void InitializeGameBoard()
        {
            // Очищаем игровое поле перед созданием
            gameBoard.Controls.Clear();
            gameBoard.RowCount = 4;
            gameBoard.ColumnCount = 4;

            // Создаём ячейки
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    Label cell = new Label
                    {
                        Dock = DockStyle.Fill,
                        BackColor = Color.LightGray,
                        Font = new Font("Arial", 24F, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Margin = new Padding(5)
                    };

                    // Добавляем ячейку в TableLayoutPanel и массив
                    gameBoard.Controls.Add(cell, col, row);
                    cells[row, col] = cell;
                }
            }
        }

        // Метод для обновления цвета и текста в зависимости от значения
        private void UpdateCell(int row, int col, int value)
        {
            cells[row, col].Text = value > 0 ? value.ToString() : "";
            cells[row, col].BackColor = GetCellColor(value);
        }

        // Метод для получения цвета ячейки по значению
        private Color GetCellColor(int value)
        {
            switch (value)
            {
                case 2: return Color.LightYellow;
                case 4: return Color.LightGoldenrodYellow;
                case 8: return Color.Orange;
                case 16: return Color.OrangeRed;
                case 32: return Color.Red;
                case 64: return Color.DarkRed;
                case 128: return Color.LightGreen;
                case 256: return Color.Green;
                case 512: return Color.LightBlue;
                case 1024: return Color.Blue;
                case 2048: return Color.Purple;
                default: return Color.LightGray;
            }
        }

        // Запуск игры при нажатии кнопки
        private void MainStartGameButton_Click(object sender, EventArgs e)
        {
        // Инициализация начального состояния (например, 2 случайные плитки)
             StartNewGame();
        }

        private void StartNewGame()
        {
            score = 0;  // Сбрасываем счёт
            LabelScore.Text = "Счёт: 0";
            InitializeGameBoard();
            PlaceRandomTile();
            PlaceRandomTile();
        }


        private void PlaceRandomTile()
        {
            var emptyCells = new List<(int, int)>();

            // Ищем пустые ячейки
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    if (string.IsNullOrEmpty(cells[row, col].Text))
                    {
                        emptyCells.Add((row, col));
                    }
                }
            }

            // Если есть свободные ячейки
            if (emptyCells.Count > 0)
            {
                // Выбираем случайную ячейку и устанавливаем 2 или 4
                var (row, col) = emptyCells[random.Next(emptyCells.Count)];
                int value = random.Next(10) == 0 ? 4 : 2; // 10% шанс на 4
                UpdateCell(row, col, value);
            }
        }

        private bool MoveLeft()
        {
            bool moved = false;

            for (int row = 0; row < 4; row++)
            {
                int[] currentRow = new int[4];
                for (int col = 0; col < 4; col++)
                {
                    currentRow[col] = string.IsNullOrEmpty(cells[row, col].Text) ? 0 : int.Parse(cells[row, col].Text);
                }

                int[] newRow = CompressAndMergeRow(currentRow);

                for (int col = 0; col < 4; col++)
                {
                    if (currentRow[col] != newRow[col])
                    {
                        moved = true;
                    }
                    UpdateCell(row, col, newRow[col]);
                }
            }

            return moved;
        }
        private bool MoveRight()
        {
            bool moved = false;

            for (int row = 0; row < 4; row++)
            {
                int[] currentRow = new int[4];
                for (int col = 0; col < 4; col++)
                {
                    currentRow[col] = string.IsNullOrEmpty(cells[row, col].Text) ? 0 : int.Parse(cells[row, col].Text);
                }

                Array.Reverse(currentRow); // Переворачиваем строку
                int[] newRow = CompressAndMergeRow(currentRow);
                Array.Reverse(newRow); // Возвращаем обратно

                for (int col = 0; col < 4; col++)
                {
                    if (currentRow[col] != newRow[col])
                    {

                        moved = true;
                    }
                    UpdateCell(row, col, newRow[col]);
                }
            }

            return moved;
        }

        private bool MoveUp()
        {
            bool moved = false;

            for (int col = 0; col < 4; col++)
            {
                int[] currentCol = new int[4];
                for (int row = 0; row < 4; row++)
                {
                    currentCol[row] = string.IsNullOrEmpty(cells[row, col].Text) ? 0 : int.Parse(cells[row, col].Text);
                }

                int[] newCol = CompressAndMergeRow(currentCol);

                for (int row = 0; row < 4; row++)
                {
                    if (currentCol[row] != newCol[row])
                    {

                        moved = true;
                    }
                    UpdateCell(row, col, newCol[row]);
                }
            }

            return moved;
        }

        private bool MoveDown()
        {
            bool moved = false;

            for (int col = 0; col < 4; col++)
            {
                int[] currentCol = new int[4];
                for (int row = 0; row < 4; row++)
                {
                    currentCol[row] = string.IsNullOrEmpty(cells[row, col].Text) ? 0 : int.Parse(cells[row, col].Text);
                }

                Array.Reverse(currentCol); // Переворачиваем колонку
                int[] newCol = CompressAndMergeRow(currentCol);
                Array.Reverse(newCol); // Возвращаем обратно

                for (int row = 0; row < 4; row++)
                {
                    if (currentCol[row] != newCol[row])
                    {

                        moved = true;
                    }
                    UpdateCell(row, col, newCol[row]);
                }
            }

            return moved;
        }

        private int[] CompressAndMergeRow(int[] row)
        {
            List<int> compressedRow = new List<int>();

            // Убираем все нули и добавляем ненулевые значения
            foreach (int value in row)
            {
                if (value != 0)
                {
                    compressedRow.Add(value);
                }
            }

            // Объединяем одинаковые значения и добавляем нули в конец
            for (int i = 0; i < compressedRow.Count - 1; i++)
            {
                if (compressedRow[i] == compressedRow[i + 1])
                {
                    compressedRow[i] *= 2;
                    UpdateScore(compressedRow[i]);  // Увеличиваем очки
                    compressedRow[i + 1] = 0;
                }
            }

            // Убираем вновь образовавшиеся нули после слияния и добавляем пустые клетки
            compressedRow = compressedRow.Where(val => val != 0).ToList();

            // Добавляем оставшиеся нули, чтобы получить массив из 4 элементов
            while (compressedRow.Count < 4)
            {
                compressedRow.Add(0);
            }

            return compressedRow.ToArray();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool moved = false;

            switch (keyData)
            {
                case Keys.Left:
                    moved = MoveLeft();
                    break;
                case Keys.Right:
                    moved = MoveRight();
                    break;
                case Keys.Up:
                    moved = MoveUp();
                    break;
                case Keys.Down:
                    moved = MoveDown();
                    break;
            }

            if (moved)
            {
                PlaceRandomTile();
                if (IsGameOver())
                {
                    MessageBox.Show("Игра окончена!", "Game Over");
                }
            }

            return base.ProcessCmdKey(ref msg, keyData); // Оставляем вызов базового метода
        }

        private bool IsGameOver()
        {
            // Проверяем наличие пустых ячеек
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    if (string.IsNullOrEmpty(cells[row, col].Text))
                    {
                        return false; // Есть пустая ячейка — игра продолжается
                    }

                    int value = int.Parse(cells[row, col].Text);

                    // Проверяем соседние ячейки на возможность хода
                    if ((row > 0 && !string.IsNullOrEmpty(cells[row - 1, col].Text) && value == int.Parse(cells[row - 1, col].Text)) ||
                        (row < 3 && !string.IsNullOrEmpty(cells[row + 1, col].Text) && value == int.Parse(cells[row + 1, col].Text)) ||
                        (col > 0 && !string.IsNullOrEmpty(cells[row, col - 1].Text) && value == int.Parse(cells[row, col - 1].Text)) ||
                        (col < 3 && !string.IsNullOrEmpty(cells[row, col + 1].Text) && value == int.Parse(cells[row, col + 1].Text)))
                    {
                        return false; // Есть доступные ходы — игра продолжается
                    }
                }
            }

            return true; // Ходов больше нет — игра окончена
        }

        private void UpdateScore(int points)
        {
            score += points;
            LabelScore.Text = $"Счет: {score}";
        }

        private void MainExitToMenuButton_Click(object sender, EventArgs e)
        {
            MenuWindow maintomenuWindow = new MenuWindow();
            maintomenuWindow.Show();
            this.Close();
        }

    }
}
