namespace _2048
{
    public partial class MenuWindow : Form
    {
        public MenuWindow()
        {
            InitializeComponent();
        }

        private void MenuStartButton_Click(object sender, EventArgs e)
        {
            // ќткрываем главное окно и скрываем текущее
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Hide();
        }

        private void MenuSettingsButton_Click(object sender, EventArgs e)
        {
            // ќткрываем окно настроек и скрываем текущее
            SettingsWindow settingsWindow = new SettingsWindow();
            settingsWindow.Show();
            this.Hide();
        }

        private void MenuRuleButton_Click(object sender, EventArgs e)
        {
            // ќткрываем окно настроек и скрываем текущее
            RuleWindow ruleWindow = new RuleWindow();
            ruleWindow.Show();
            this.Hide();
        }

        private void MenuExitButton_Click(object sender, EventArgs e)
        {
            // «акрываем приложение
            Application.Exit();
        }
    }
}
