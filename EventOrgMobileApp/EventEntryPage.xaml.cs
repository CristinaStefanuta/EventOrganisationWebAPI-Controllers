using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventOrgMobileApp.Models;

namespace EventOrgMobileApp;

public partial class EventEntryPage : ContentPage
{
    public EventEntryPage()
    {
        InitializeComponent();
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listView.ItemsSource = await App.Database.GetEventsAsync();
    }
    async void OnEventAddedClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EventPage
        {
            BindingContext = new EventVenue()
        });
    }
    async void OnListViewItemSelected(object sender,
        SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem != null)
        {
            await Navigation.PushAsync(new EventPage
            {
                BindingContext = e.SelectedItem as EventVenue
            });
        }
    }
}