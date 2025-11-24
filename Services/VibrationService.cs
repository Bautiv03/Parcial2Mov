using Microsoft.Maui.Devices;

namespace MyApp.Services;

public class VibrationService
{
    public void VibrateShort()
    {
        Vibration.Vibrate(TimeSpan.FromMilliseconds(200));
    }

    public void VibrateLong()
    {
        Vibration.Vibrate(TimeSpan.FromSeconds(1));
    }

    public void Cancel() => Vibration.Cancel();
}
