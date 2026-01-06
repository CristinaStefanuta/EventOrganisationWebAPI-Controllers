using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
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

}