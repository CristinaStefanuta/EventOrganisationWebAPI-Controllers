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
        try
        {
            var elist = (EventTasks)BindingContext;
            elist.Date = DateTime.UtcNow;
    
            EventVenue selectedVenue = (EventPicker.SelectedItem as EventVenue);
    
            if (selectedVenue == null)
            {
                await DisplayAlert("Eroare Salvare", "Vă rugăm selectați o sala de evenimente din listă.", "OK");
                return; 
            }
    
            elist.EventID = selectedVenue.ID; 
    
            await App.Database.SaveEventTaskAsync(elist);
        
            SelectedEventLabel.Text = $"Sala de evenimente salvata: {selectedVenue.EventVenueName}";
        
            await DisplayAlert("Succes", $"Lista a fost asociată cu sala de evenimente {selectedVenue.EventVenueName}", "OK");

        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare neașteptată la salvare", 
                $"A apărut o eroare: {ex.Message}", "OK");
        }
    }
    
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (EventTasks)BindingContext;
        await App.Database.DeleteEventTasksAsync(slist);
        await Navigation.PopAsync();
    }
    
    async void OnDeleteEventButtonClicked(object sender, EventArgs e)
    {
        var selectedVenue = (EventPicker.SelectedItem as EventVenue); 

        if (selectedVenue == null)
        {
            await DisplayAlert("Eroare", "Vă rugăm selectați o sala de evenimente pentru ștergere.", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Confirmare Ștergere", 
            $"Sunteți sigur că doriți să ștergeți sala de evenimente: {selectedVenue.EventVenueName}?", 
            "Da", "Nu");
    
        if (confirm)
        {
            await App.Database.DeleteShopAsync(selectedVenue);
            
            var items = await App.Database.GetEventsAsync();
            EventPicker.ItemsSource = (System.Collections.IList)items;
            EventPicker.SelectedItem = null; 
        }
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
        EventPicker.ItemsSource = (System.Collections.IList)items;
        EventPicker.ItemDisplayBinding = new Binding("EventVenueName"); 
    
        var eventl = (EventTasks)BindingContext;
        listView.ItemsSource = await App.Database.GetListProductsAsync(eventl.ID);
    
        if (eventl.EventID != 0)
        {
            var currentEvent = items.FirstOrDefault(e => e.ID == eventl.EventID);
        
            if (currentEvent != null)
            {
                EventPicker.SelectedItem = currentEvent;
            
                SelectedEventLabel.Text = $"Sala de evenimente salvata: {currentEvent.EventVenueName}";
            }
        }
    }
    
    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        if (listView.SelectedItem == null)
        {
            await DisplayAlert("Eroare", "Vă rugăm selectați un produs din listă pentru ștergere.", "OK");
            return;
        }

        var productToDelete = listView.SelectedItem as Product;
    
        if (productToDelete != null)
        {
            var currentEventList = (EventTasks)this.BindingContext;

            bool confirm = await DisplayAlert("Confirmare Ștergere", 
                $"Sunteți sigur că doriți să ștergeți produsul: {productToDelete.Description}?", 
                "Da", "Nu");

            if (confirm)
            {
                await App.Database.DeleteProductAsync(productToDelete);

                if (currentEventList != null)
                {
                    listView.ItemsSource = await App.Database.GetProductsAsync();
                }

                listView.SelectedItem = null;
            }
        }
    }
}