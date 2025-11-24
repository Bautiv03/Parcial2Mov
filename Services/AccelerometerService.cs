using Microsoft.Maui.Devices.Sensors;

namespace MyApp.Services;

public class AccelerometerService
{
    public event Action<AccelerometerData>? OnReading;

    public void Start()
    {
        Accelerometer.ReadingChanged += (s, e) =>
        {
            OnReading?.Invoke(e.Reading);
        };

        Accelerometer.Start(SensorSpeed.Game);
    }

    public void Stop()
    {
        Accelerometer.Stop();
    }
}
