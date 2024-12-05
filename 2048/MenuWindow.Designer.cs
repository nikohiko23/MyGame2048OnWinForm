namespace _2048
{
    partial class MenuWindow
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Label2048 = new Label();
            MenuStartButton = new Button();
            MenuRuleButton = new Button();
            MenuSettingsButton = new Button();
            MenuExitButton = new Button();
            SuspendLayout();
            // 
            // Label2048
            // 
            Label2048.AutoSize = true;
            Label2048.Font = new Font("Showcard Gothic", 80F);
            Label2048.ForeColor = Color.FromArgb(128, 64, 0);
            Label2048.Location = new Point(221, 9);
            Label2048.Name = "Label2048";
            Label2048.Size = new Size(361, 167);
            Label2048.TabIndex = 0;
            Label2048.Text = "2048";
            // 
            // MenuStartButton
            // 
            MenuStartButton.BackColor = Color.Peru;
            MenuStartButton.Font = new Font("Lucida Fax", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MenuStartButton.ForeColor = Color.White;
            MenuStartButton.Location = new Point(277, 235);
            MenuStartButton.Margin = new Padding(3, 4, 3, 4);
            MenuStartButton.Name = "MenuStartButton";
            MenuStartButton.Size = new Size(242, 81);
            MenuStartButton.TabIndex = 1;
            MenuStartButton.Text = "Играть";
            MenuStartButton.UseVisualStyleBackColor = false;
            MenuStartButton.Click += MenuStartButton_Click;
            // 
            // MenuRuleButton
            // 
            MenuRuleButton.BackColor = Color.Peru;
            MenuRuleButton.Font = new Font("Lucida Fax", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MenuRuleButton.ForeColor = Color.White;
            MenuRuleButton.Location = new Point(277, 324);
            MenuRuleButton.Margin = new Padding(3, 4, 3, 4);
            MenuRuleButton.Name = "MenuRuleButton";
            MenuRuleButton.Size = new Size(242, 81);
            MenuRuleButton.TabIndex = 2;
            MenuRuleButton.Text = "Правила";
            MenuRuleButton.UseVisualStyleBackColor = false;
            MenuRuleButton.Click += MenuRuleButton_Click;
            // 
            // MenuSettingsButton
            // 
            MenuSettingsButton.BackColor = Color.Peru;
            MenuSettingsButton.Font = new Font("Lucida Fax", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MenuSettingsButton.ForeColor = Color.White;
            MenuSettingsButton.Location = new Point(277, 413);
            MenuSettingsButton.Margin = new Padding(3, 4, 3, 4);
            MenuSettingsButton.Name = "MenuSettingsButton";
            MenuSettingsButton.Size = new Size(242, 81);
            MenuSettingsButton.TabIndex = 3;
            MenuSettingsButton.Text = "Настройки";
            MenuSettingsButton.UseVisualStyleBackColor = false;
            MenuSettingsButton.Click += MenuSettingsButton_Click;
            // 
            // MenuExitButton
            // 
            MenuExitButton.BackColor = Color.Peru;
            MenuExitButton.Font = new Font("Lucida Fax", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MenuExitButton.ForeColor = Color.White;
            MenuExitButton.Location = new Point(277, 503);
            MenuExitButton.Margin = new Padding(3, 4, 3, 4);
            MenuExitButton.Name = "MenuExitButton";
            MenuExitButton.Size = new Size(242, 81);
            MenuExitButton.TabIndex = 4;
            MenuExitButton.Text = "Выход";
            MenuExitButton.UseVisualStyleBackColor = false;
            MenuExitButton.Click += MenuExitButton_Click;
            // 
            // MenuWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Moccasin;
            ClientSize = new Size(782, 615);
            Controls.Add(MenuExitButton);
            Controls.Add(MenuSettingsButton);
            Controls.Add(MenuRuleButton);
            Controls.Add(MenuStartButton);
            Controls.Add(Label2048);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MenuWindow";
            Text = "2048";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Label2048;
        private Button MenuStartButton;
        private Button MenuRuleButton;
        private Button MenuSettingsButton;
        private Button MenuExitButton;
    }
}
