using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventOrgMobileApp.Models;

namespace EventOrgMobileApp;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var elist = (EventTasks)BindingContext;
        elist.Date = DateTime.UtcNow;
        await App.Database.SaveEventTaskAsync(elist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var elist = (EventTasks)BindingContext;
        await App.Database.DeleteEventTasksAsync(elist);
        await Navigation.PopAsync();
    }
    
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        var eventList = (EventTasks)this.BindingContext;

        await Navigation.PushAsync(new ProductPage(eventList));
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
    
        var items = await App.Database.GetEventsAsync();
    
        var eventl = (EventTasks)BindingContext;
        
        listView.ItemsSource = await App.Database.GetListProductsAsync(eventl.ID);
    }
}