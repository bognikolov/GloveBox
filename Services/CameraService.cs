using GloveBox.Services.Interfaces;

namespace GloveBox.Services
{
    public class CameraService : ICameraService
    {
        private static bool _isBusy;

        public async Task<string?> TakePhotoAsync()
        {
            if (_isBusy) return null;
            _isBusy = true;
            try
            {
                if (!MediaPicker.Default.IsCaptureSupported)
                    return null;

                FileResult? photo = null;
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    photo = await MediaPicker.Default.CapturePhotoAsync(
                        new MediaPickerOptions { Title = "Take Receipt Photo" });
                });

                if (photo is null) return null;
                return await SavePhotoAsync(photo);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"TakePhotoAsync error: {ex}");
                return null;
            }
            finally
            {
                await Task.Delay(300);
                _isBusy = false;
            }
        }

        public async Task<string?> PickPhotoAsync()
        {
            if (_isBusy) return null;
            _isBusy = true;
            try
            {
                FileResult? photo = null;
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    photo = await MediaPicker.Default.PickPhotoAsync(
                        new MediaPickerOptions { Title = "Pick Receipt Photo" });
                });

                if (photo is null) return null;
                return await SavePhotoAsync(photo);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PickPhotoAsync error: {ex}");
                return null;
            }
            finally
            {
                await Task.Delay(300);
                _isBusy = false;
            }
        }

        private static async Task<string?> SavePhotoAsync(FileResult photo)
        {
            var localFolder = FileSystem.AppDataDirectory;
            var fileName = $"receipt_{Guid.NewGuid():N}.jpg";
            var localFilePath = Path.Combine(localFolder, fileName);

            try
            {
                byte[] imageBytes;
                using (var sourceStream = await photo.OpenReadAsync())
                using (var ms = new MemoryStream())
                {
                    await sourceStream.CopyToAsync(ms);
                    imageBytes = ms.ToArray();
                }

                await File.WriteAllBytesAsync(localFilePath, imageBytes);
                return localFilePath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SavePhotoAsync error: {ex}");
                return null;
            }
        }
    }
}
