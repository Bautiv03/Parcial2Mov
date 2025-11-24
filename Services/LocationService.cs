using Microsoft.Maui.Devices.Sensors;

namespace MyApp.Services;

public class LocationService
{
    public async Task<Location?> GetLocationAsync()
    {
        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.High);
            return await Geolocation.GetLocationAsync(request);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error obteniendo ubicación: {ex.Message}");
            return null;
        }
    }
}
