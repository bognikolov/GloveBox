namespace GloveBox.Services.Interfaces
{
    public interface ISettingsService
    {
        string Theme { get; set; }
        string Language { get; set; }
        event EventHandler SettingsChanged;
        string Translate(string key);
    }
}
