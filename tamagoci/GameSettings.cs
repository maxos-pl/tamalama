using System.ComponentModel;

namespace tamagoci
{
    public class GameSettings : INotifyPropertyChanged
    {
        private static GameSettings _instance = new GameSettings();
        public static GameSettings Instance => _instance;

        private int _difficulty = 0; 
        private bool _soundEnabled = true;
        private int _theme = 0; 

        public int Difficulty
        {
            get => _difficulty;
            set
            {
                _difficulty = value;
                OnPropertyChanged(nameof(Difficulty));
            }
        }

        public bool SoundEnabled
        {
            get => _soundEnabled;
            set
            {
                _soundEnabled = value;
                OnPropertyChanged(nameof(SoundEnabled));
            }
        }

        public int Theme
        {
            get => _theme;
            set
            {
                _theme = value;
                OnPropertyChanged(nameof(Theme));
            }
        }

        public void RestoreDefaults()
        {
            Difficulty = 0;
            SoundEnabled = true;
            Theme = 0;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}