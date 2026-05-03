namespace GloveBox.Services.Interfaces
{
    public interface ICameraService
    {
        Task<string?> TakePhotoAsync();
        Task<string?> PickPhotoAsync();
    }
}
