using EventOrgMobileApp.Models;

namespace EventOrgMobileApp.Data;

public class EventTasksDatabase
{
    IRestService restService;

    public EventTasksDatabase(IRestService service)
    {
        restService = service;
    }

    public Task<List<Product>> GetProductsAsync()
    {
        return restService.RefreshProductsAsync();
    }

    public async Task SaveProductAsync(Product product)
    {
        bool isNew = (product.ID == 0);
        await restService.SaveProductAsync(product, isNew);
    }

    public Task DeleteProductAsync(Product product)
    {
        return restService.DeleteProductAsync(product.ID);
    }

    public Task<List<EventTasks>> GetEventTasksAsync()
    {
        return restService.RefreshDataAsync();
    }

    public async Task SaveEventTaskAsync(EventTasks elist)
    {
        bool isNew = (elist.ID == 0);
        await restService.SaveEventTasksAsync(elist, isNew);
    }

    public Task DeleteEventTasksAsync(EventTasks elist)
    {
        return restService.DeleteEventTasksAsync(elist.ID);
    }

    public Task<List<EventVenue>> GetEventsAsync()
    {
        return restService.RefreshVenuesAsync();
    }

    public async Task SaveEventAsync(EventVenue eventInfo)
    {
        bool isNew = (eventInfo.ID == 0);
        await restService.SaveVenueAsync(eventInfo, isNew);
    }
    
    public Task SaveListProductAsync(ListProduct listp)
    {
        bool isNew = (listp.ID == 0);
        return restService.SaveListProductAsync(listp, isNew);
    }

    public Task<List<Product>> GetListProductsAsync(int eventListId)
    {
        return restService.GetListProductsAsync(eventListId);
    }
}