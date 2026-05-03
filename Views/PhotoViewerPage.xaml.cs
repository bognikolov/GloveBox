namespace GloveBox.Views
{
    [QueryProperty(nameof(ImagePath), "ImagePath")]
    public partial class PhotoViewerPage : ContentPage
    {
        public string ImagePath
        {
            set => FullImage.Source = ImageSource.FromFile(Uri.UnescapeDataString(value));
        }

        public PhotoViewerPage()
        {
            InitializeComponent();
        }

        private async void OnCloseClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
