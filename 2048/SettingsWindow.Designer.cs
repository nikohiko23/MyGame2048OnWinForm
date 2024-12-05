namespace _2048
{
    partial class SettingsWindow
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
            SettingsExitToMenuButton = new Button();
            SuspendLayout();
            // 
            // SettingsExitToMenuButton
            // 
            SettingsExitToMenuButton.BackColor = Color.Peru;
            SettingsExitToMenuButton.Font = new Font("Lucida Fax", 18F);
            SettingsExitToMenuButton.ForeColor = Color.White;
            SettingsExitToMenuButton.Location = new Point(266, 517);
            SettingsExitToMenuButton.Margin = new Padding(3, 4, 3, 4);
            SettingsExitToMenuButton.Name = "SettingsExitToMenuButton";
            SettingsExitToMenuButton.Size = new Size(242, 81);
            SettingsExitToMenuButton.TabIndex = 2;
            SettingsExitToMenuButton.Text = "Назад в меню";
            SettingsExitToMenuButton.UseVisualStyleBackColor = false;
            SettingsExitToMenuButton.Click += SettingsExitToMenuButton_Click;
            // 
            // SettingsWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Moccasin;
            ClientSize = new Size(782, 615);
            Controls.Add(SettingsExitToMenuButton);
            Margin = new Padding(3, 4, 3, 4);
            Name = "SettingsWindow";
            Text = "2048";
            ResumeLayout(false);
        }

        #endregion

        private Button SettingsExitToMenuButton;
    }
}