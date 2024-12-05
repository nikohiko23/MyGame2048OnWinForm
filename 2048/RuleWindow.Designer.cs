namespace _2048
{
    partial class RuleWindow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RuleWindow));
            RuleExitToMenuButton = new Button();
            LabelRull = new Label();
            LabelMainRull = new Label();
            SuspendLayout();
            // 
            // RuleExitToMenuButton
            // 
            RuleExitToMenuButton.BackColor = Color.Peru;
            RuleExitToMenuButton.Font = new Font("Lucida Fax", 18F);
            RuleExitToMenuButton.ForeColor = Color.White;
            RuleExitToMenuButton.Location = new Point(254, 527);
            RuleExitToMenuButton.Margin = new Padding(3, 4, 3, 4);
            RuleExitToMenuButton.Name = "RuleExitToMenuButton";
            RuleExitToMenuButton.Size = new Size(242, 81);
            RuleExitToMenuButton.TabIndex = 2;
            RuleExitToMenuButton.Text = "Назад в меню";
            RuleExitToMenuButton.UseVisualStyleBackColor = false;
            RuleExitToMenuButton.Click += RuleExitToMenuButton_Click;
            // 
            // LabelRull
            // 
            LabelRull.AutoSize = true;
            LabelRull.Font = new Font("Lucida Fax", 22F);
            LabelRull.ForeColor = Color.FromArgb(128, 64, 0);
            LabelRull.Location = new Point(287, 6);
            LabelRull.Name = "LabelRull";
            LabelRull.Size = new Size(170, 42);
            LabelRull.TabIndex = 3;
            LabelRull.Text = "Правила";
            // 
            // LabelMainRull
            // 
            LabelMainRull.AutoSize = true;
            LabelMainRull.Font = new Font("Lucida Fax", 13F);
            LabelMainRull.ForeColor = Color.FromArgb(128, 64, 0);
            LabelMainRull.Location = new Point(31, 48);
            LabelMainRull.Name = "LabelMainRull";
            LabelMainRull.Size = new Size(725, 475);
            LabelMainRull.TabIndex = 4;
            LabelMainRull.Text = resources.GetString("LabelMainRull.Text");
            // 
            // RuleWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Moccasin;
            ClientSize = new Size(782, 615);
            Controls.Add(LabelMainRull);
            Controls.Add(LabelRull);
            Controls.Add(RuleExitToMenuButton);
            Margin = new Padding(3, 4, 3, 4);
            Name = "RuleWindow";
            Text = "2048";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button RuleExitToMenuButton;
        private Label LabelRull;
        private Label LabelMainRull;
    }
}