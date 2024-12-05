
namespace _2048
{
    partial class MainWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            MainExitToMenuButton = new Button();
            MainStartGameButton = new Button();
            LabelScore = new Label();
            gameBoard = new TableLayoutPanel();
            SuspendLayout();
            // 
            // MainExitToMenuButton
            // 
            MainExitToMenuButton.BackColor = Color.Peru;
            MainExitToMenuButton.Font = new Font("Lucida Fax", 18F);
            MainExitToMenuButton.ForeColor = Color.White;
            MainExitToMenuButton.Location = new Point(262, 521);
            MainExitToMenuButton.Margin = new Padding(3, 4, 3, 4);
            MainExitToMenuButton.Name = "MainExitToMenuButton";
            MainExitToMenuButton.Size = new Size(242, 81);
            MainExitToMenuButton.TabIndex = 3;
            MainExitToMenuButton.Text = "Назад в меню";
            MainExitToMenuButton.UseVisualStyleBackColor = false;
            MainExitToMenuButton.Click += MainExitToMenuButton_Click;
            // 
            // MainStartGameButton
            // 
            MainStartGameButton.BackColor = Color.Peru;
            MainStartGameButton.Font = new Font("Lucida Fax", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MainStartGameButton.ForeColor = Color.White;
            MainStartGameButton.Location = new Point(112, 46);
            MainStartGameButton.Margin = new Padding(3, 4, 3, 4);
            MainStartGameButton.Name = "MainStartGameButton";
            MainStartGameButton.Size = new Size(242, 81);
            MainStartGameButton.TabIndex = 4;
            MainStartGameButton.Text = "Играть";
            MainStartGameButton.UseVisualStyleBackColor = false;
            MainStartGameButton.Click += MainStartGameButton_Click;
            // 
            // LabelScore
            // 
            LabelScore.AutoSize = true;
            LabelScore.Font = new Font("Lucida Fax", 39F);
            LabelScore.ForeColor = Color.FromArgb(128, 64, 0);
            LabelScore.Location = new Point(391, 53);
            LabelScore.Name = "LabelScore";
            LabelScore.Size = new Size(263, 74);
            LabelScore.TabIndex = 5;
            LabelScore.Text = "Счет: 0";
            // 
            // gameBoard
            // 
            gameBoard.BackColor = Color.White;
            gameBoard.ColumnCount = 4;
            gameBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            gameBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            gameBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            gameBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            gameBoard.Font = new Font("Lucida Fax", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gameBoard.Location = new Point(112, 159);
            gameBoard.Name = "gameBoard";
            gameBoard.RowCount = 4;
            gameBoard.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            gameBoard.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            gameBoard.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            gameBoard.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            gameBoard.Size = new Size(542, 338);
            gameBoard.TabIndex = 6;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Moccasin;
            ClientSize = new Size(782, 615);
            Controls.Add(gameBoard);
            Controls.Add(LabelScore);
            Controls.Add(MainStartGameButton);
            Controls.Add(MainExitToMenuButton);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainWindow";
            Text = "2048";
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Button MainExitToMenuButton;
        private Button MainStartGameButton;
        private Label LabelScore;
        private TableLayoutPanel gameBoard;
    }
}