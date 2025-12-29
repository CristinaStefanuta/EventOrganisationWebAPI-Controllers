using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventOrgMobileApp.Models;

namespace EventOrgMobileApp;

public partial class EventPage : ContentPage
{
    public EventPage()
    {
        InitializeComponent();
    }
    
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var eventVenue = (EventVenue)BindingContext;
        await App.Database.SaveEventAsync(eventVenue);
        await Navigation.PopAsync();
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var eventVenue = (EventVenue)BindingContext;
        var address = eventVenue.Address; 

        if (!string.IsNullOrEmpty(address))
        {
            var locations = await Geocoding.GetLocationsAsync(address);
            var location = locations?.FirstOrDefault();

            if (location != null)
            {
                var options = new MapLaunchOptions { Name = eventVenue.EventVenueName };
                await Map.OpenAsync(location, options);
            }
            else
            {
                await DisplayAlert("Error", "Location not found.", "OK");
            }
        }
        else
        {
            await DisplayAlert("Error", "No address provided for this event.", "OK");
        }
    }

}