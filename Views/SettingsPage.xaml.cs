using GloveBox.Services.Interfaces;
using GloveBox.ViewModels;

namespace GloveBox.Views
{
    public partial class SettingsPage : ContentPage
    {
        private readonly SettingsViewModel _viewModel;
        private readonly ISettingsService _settings;

        private static readonly Color ActiveColor = Color.FromArgb("#512BD4");
        private static readonly Color InactiveColor = Color.FromArgb("#E0E0E0");

        public SettingsPage(SettingsViewModel viewModel, ISettingsService settings)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _settings = settings;
            BindingContext = _viewModel;
            UpdateSelectionVisuals();
        }

        private void UpdateSelectionVisuals()
        {
            LightThemeBorder.Stroke = _settings.Theme == "Light" ? ActiveColor : InactiveColor;
            DarkThemeBorder.Stroke = _settings.Theme == "Dark" ? ActiveColor : InactiveColor;
            EnglishBorder.Stroke = _settings.Language == "English" ? ActiveColor : InactiveColor;
            BulgarianBorder.Stroke = _settings.Language == "Bulgarian" ? ActiveColor : InactiveColor;
        }

        private void OnLightThemeTapped(object? sender, TappedEventArgs e)
        {
            _viewModel.SelectedTheme = "Light";
            UpdateSelectionVisuals();
        }

        private void OnDarkThemeTapped(object? sender, TappedEventArgs e)
        {
            _viewModel.SelectedTheme = "Dark";
            UpdateSelectionVisuals();
        }

        private void OnEnglishTapped(object? sender, TappedEventArgs e)
        {
            _viewModel.SelectedLanguage = "English";
            UpdateSelectionVisuals();
        }

        private void OnBulgarianTapped(object? sender, TappedEventArgs e)
        {
            _viewModel.SelectedLanguage = "Bulgarian";
            UpdateSelectionVisuals();
        }
    }
}
