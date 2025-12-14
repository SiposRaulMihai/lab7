using System;
using SiposRaulMihaiLab7.Models;
using Plugin.LocalNotification;

namespace SiposRaulMihaiLab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CheckDistanceAndNotify();
    }

    private async Task CheckDistanceAndNotify()
    {
        var shop = (Shop)BindingContext;
        if (string.IsNullOrEmpty(shop.Adress))
            return;

        try
        {
            var locations = await Geocoding.Default.GetLocationsAsync(shop.Adress);
            var shopLocation = locations?.FirstOrDefault();

            if (shopLocation != null)
            {
                var currentLocation = await Geolocation.Default.GetLastKnownLocationAsync();
                if (currentLocation == null)
                {
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium);
                    currentLocation = await Geolocation.Default.GetLocationAsync(request);
                }

                if (currentLocation != null)
                {
                    var distance = Location.CalculateDistance(currentLocation, shopLocation, DistanceUnits.Kilometers);

                    if (distance < 5)
                    {
                        var notification = new NotificationRequest
                        {
                            NotificationId = 1000,
                            Title = "Shop Nearby!",
                            Description = $"You are {distance:F2} km away from {shop.ShopName}",
                            Schedule = new NotificationRequestSchedule
                            {
                                NotifyTime = DateTime.Now.AddSeconds(1)
                            }
                        };

                        await LocalNotificationCenter.Current.Show(notification);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Silently handle location errors
            System.Diagnostics.Debug.WriteLine($"Location error: {ex.Message}");
        }
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.DeleteShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        if (!string.IsNullOrEmpty(shop.Adress))
        {
            try
            {
                var locations = await Geocoding.Default.GetLocationsAsync(shop.Adress);
                var location = locations?.FirstOrDefault();

                if (location != null)
                {
                    var mapLaunchOptions = new MapLaunchOptions
                    {
                        Name = shop.ShopName
                    };

                    await Map.Default.OpenAsync(location, mapLaunchOptions);
                }
                else
                {
                    await DisplayAlert("Error", "Unable to find location", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Unable to open map: {ex.Message}", "OK");
            }
        }
        else
        {
            await DisplayAlert("Error", "Please enter an address", "OK");
        }
    }
}
