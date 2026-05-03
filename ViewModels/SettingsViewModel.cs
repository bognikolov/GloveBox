using GloveBox.Services.Interfaces;
using GloveBox.ViewModels.Base;
using System.Windows.Input;

namespace GloveBox.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly ISettingsService _settings;

        public string LabelLight => _settings.Translate("Light");
        public string LabelDark => _settings.Translate("Dark");

        private string _selectedTheme;
        public string SelectedTheme
        {
            get => _selectedTheme;
            set
            {
                if (SetProperty(ref _selectedTheme, value))
                    _settings.Theme = value;
            }
        }

        private string _selectedLanguage;
        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (SetProperty(ref _selectedLanguage, value))
                    _settings.Language = value;
            }
        }

        public string LabelTheme => _settings.Translate("Theme");
        public string LabelLanguage => _settings.Translate("Language");
        public string LabelSettings => _settings.Translate("Settings");

        public SettingsViewModel(ISettingsService settings)
        {
            _settings = settings;
            _selectedTheme = settings.Theme;
            _selectedLanguage = settings.Language;
            Title = settings.Translate("Settings");
            settings.SettingsChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(LabelTheme));
                OnPropertyChanged(nameof(LabelLanguage));
                OnPropertyChanged(nameof(LabelSettings));
                OnPropertyChanged(nameof(LabelLight));
                OnPropertyChanged(nameof(LabelDark));
                Title = settings.Translate("Settings");
            };
        }
    }
}