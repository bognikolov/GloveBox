using GloveBox.Services.Interfaces;

namespace GloveBox
{
    public partial class App : Application
    {
        public App(ISettingsService settings)
        {
            InitializeComponent();
            UserAppTheme = settings.Theme == "Dark" ? AppTheme.Dark : AppTheme.Light;
            settings.SettingsChanged += (s, e) =>
            {
                UserAppTheme = settings.Theme == "Dark" ? AppTheme.Dark : AppTheme.Light;
            };
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
