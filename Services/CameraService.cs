using Microsoft.Maui.Media;

namespace MyApp.Services;

public class CameraService
{
    public async Task<FileResult?> TakePhotoAsync()
    {
        try
        {
            return await MediaPicker.Default.CapturePhotoAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al sacar foto: {ex.Message}");
            return null;
        }
    }

    public async Task<FileResult?> PickImageAsync()
    {
        try
        {
            return await MediaPicker.Default.PickPhotoAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al elegir foto: {ex.Message}");
            return null;
        }
    }
}
