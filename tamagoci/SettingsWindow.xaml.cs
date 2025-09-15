using System.Windows;

namespace tamagoci
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            
            MessageBox.Show("Настройки сохранены!");
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            
            GameSettings.Instance.RestoreDefaults();
            this.Close();
        }
    }
}