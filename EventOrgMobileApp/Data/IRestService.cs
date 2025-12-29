using EventOrgMobileApp.Models;

namespace EventOrgMobileApp.Data;

public interface IRestService
{
    Task<List<EventTasks>> RefreshDataAsync();
    Task SaveEventTasksAsync(EventTasks item, bool isNewItem);
    Task DeleteEventTasksAsync(int id);
    
    Task<List<Product>> RefreshProductsAsync();
    Task SaveProductAsync(Product item, bool isNewItem);
    Task DeleteProductAsync(int id);

    Task<List<EventVenue>> RefreshVenuesAsync();
    Task SaveVenueAsync(EventVenue item, bool isNewItem);
    Task DeleteVenueAsync(int id);
    
    Task SaveListProductAsync(ListProduct item, bool isNewItem);
    Task<List<Product>> GetListProductsAsync(int eventListId);
}