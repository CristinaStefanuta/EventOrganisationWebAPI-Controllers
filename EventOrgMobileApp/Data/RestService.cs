using System.Text;
using EventOrgMobileApp.Models;
using Newtonsoft.Json;

namespace EventOrgMobileApp.Data;

public class RestService : IRestService
{
    HttpClient client;

//se va modifica ulterior cu ip-ul si portul corespunzator
    string BaseUrl = "https://conor-unretaining-ungratefully.ngrok-free.dev";
    public List<EventTasks> Items { get; private set; }

    public RestService()
    {
        var httpClientHandler = new HttpClientHandler();
        httpClientHandler.ServerCertificateCustomValidationCallback =
            (message, cert, chain, errors) => { return true; };
        client = new HttpClient(httpClientHandler);
    }

    public async Task<List<EventTasks>> RefreshDataAsync()
    {
        Items = new List<EventTasks>();
        Uri uri = new Uri(string.Format(BaseUrl, string.Empty));
        try
        {
            HttpResponseMessage response = await client.GetAsync(uri);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                Items = JsonConvert.DeserializeObject<List<EventTasks>>(content);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"\tERROR {0}", ex.Message);
        }

        return Items;
    }

    public async Task SaveEventTasksAsync(EventTasks item, bool isNewItem = true)
    {
        Uri uri = new Uri(string.Format(BaseUrl, string.Empty));
        try
        {
            string json = JsonConvert.SerializeObject(item);
            StringContent content = new StringContent(json, Encoding.UTF8,
                "application/json");
            HttpResponseMessage response = null;
            if (isNewItem)
            {
                response = await client.PostAsync(uri, content);
            }
            else
            {
                response = await client.PutAsync(uri, content);
            }

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine(@"\tTodoItem successfully saved.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"\tERROR {0}", ex.Message);
        }
    }

    public async Task DeleteEventTasksAsync(int id)
    {
        Uri uri = new Uri(string.Format(BaseUrl, id));
        try
        {
            HttpResponseMessage response = await client.DeleteAsync(uri);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine(@"\tTodoItem successfully deleted.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"\tERROR {0}", ex.Message);
        }
    }
    
    public async Task<List<Product>> RefreshProductsAsync()
    {
        List<Product> items = new List<Product>();
        Uri uri = new Uri($"{BaseUrl}/products"); 

        try
        {
            HttpResponseMessage response = await client.GetAsync(uri);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                items = JsonConvert.DeserializeObject<List<Product>>(content);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"\tERROR {0}", ex.Message);
        }

        return items;
    }

    public async Task SaveProductAsync(Product item, bool isNewItem)
    {
        try
        {
            string json = JsonConvert.SerializeObject(item);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            if (isNewItem)
            {
                // POST: api/products
                Uri uri = new Uri($"{BaseUrl}/products");
                await client.PostAsync(uri, content);
            }
            else
            {
                // PUT: api/products/{id}
                Uri uri = new Uri($"{BaseUrl}/products/{item.ID}");
                await client.PutAsync(uri, content);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"\tERROR {0}", ex.Message);
        }
    }

    public async Task DeleteProductAsync(int id)
    {
        try
        {
            // DELETE: api/products/{id}
            Uri uri = new Uri($"{BaseUrl}/products/{id}");
            await client.DeleteAsync(uri);
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"\tERROR {0}", ex.Message);
        }
    }

    public async Task<List<EventVenue>> RefreshVenuesAsync()
    {
        List<EventVenue> items = new List<EventVenue>();
        Uri uri = new Uri($"{BaseUrl}/eventvenues"); 

        try
        {
            HttpResponseMessage response = await client.GetAsync(uri);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                items = JsonConvert.DeserializeObject<List<EventVenue>>(content);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"\tERROR {0}", ex.Message);
        }

        return items;
    }

    public async Task SaveVenueAsync(EventVenue item, bool isNewItem)
    {
        try
        {
            string json = JsonConvert.SerializeObject(item);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            if (isNewItem)
            {
                Uri uri = new Uri($"{BaseUrl}/eventvenues");
                await client.PostAsync(uri, content);
            }
            else
            {
                Uri uri = new Uri($"{BaseUrl}/eventvenues/{item.ID}");
                await client.PutAsync(uri, content);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"\tERROR {0}", ex.Message);
        }
    }

    public async Task DeleteVenueAsync(int id)
    {
        try
        {
            Uri uri = new Uri($"{BaseUrl}/eventvenues/{id}");
            await client.DeleteAsync(uri);
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"\tERROR {0}", ex.Message);
        }
    }
    
    public async Task SaveListProductAsync(ListProduct item, bool isNewItem)
    {
        try
        {
            string json = JsonConvert.SerializeObject(item);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            if (isNewItem)
            {
                Uri uri = new Uri($"{BaseUrl}/listproducts");
                await client.PostAsync(uri, content);
            }
            else
            {
                Uri uri = new Uri($"{BaseUrl}/listproducts/{item.ID}");
                await client.PutAsync(uri, content);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"\tERROR {0}", ex.Message);
        }
    }

    public async Task<List<Product>> GetListProductsAsync(int eventListId)
    {
        List<Product> items = new List<Product>();
        Uri uri = new Uri($"{BaseUrl}/listproducts?eventListId={eventListId}"); 
    
        try
        {
            HttpResponseMessage response = await client.GetAsync(uri);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                items = JsonConvert.DeserializeObject<List<Product>>(content);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(@"\tERROR {0}", ex.Message);
        }
        return items;
    }
}
