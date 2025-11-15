using System.Net;
using System.Text;
using System.Text.Json;

namespace RegieMaster_API
{
    public class GenericClient
    {
        protected HttpClient HttpClient { get; set; }

        protected async Task<T?> GetFromRoute<T>(string route)
        {
            try
            {
                Uri uri = new(route, UriKind.RelativeOrAbsolute); // create uri from route
                HttpResponseMessage response = await HttpClient.GetAsync(uri); // get call
                T? item = default;
                switch(response.StatusCode) // get response code
                {
                    case HttpStatusCode.OK:
                        string content = await response.Content.ReadAsStringAsync();
                        var serializerOptions = new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            WriteIndented = true
                        };
                        item = JsonSerializer.Deserialize<T>(content, serializerOptions);
                        return item;
                    case HttpStatusCode.BadRequest:
                        throw new WebException($"The route {route} was a bad request.");
                    case HttpStatusCode.Unauthorized:
                        throw new WebException($"The route {route} was unauthorized.");
                    case HttpStatusCode.NotFound:
                        throw new WebException($"The route {route} was not found.");
                    case HttpStatusCode.InternalServerError:
                        throw new WebException($"The route {route} returned an internal server error.");
                    default:
                        return item;
                }
            }
            catch { throw new WebException($"The route {route} could not be reached."); }      
        }

        protected async Task<T?> PostItem<T>(string route, T item) where T : class
        {
            try
            {
                Uri uri = new Uri($"{route}", UriKind.RelativeOrAbsolute); // create uri from route
                var serializerOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                };
                string json = JsonSerializer.Serialize<T>(item, serializerOptions);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await HttpClient.PostAsync(uri, content); // post call
                // string responseContent = handlerResponse(response);
                switch (response.StatusCode)
                {
                    case HttpStatusCode.Created:
                        string responseContent = await response.Content.ReadAsStringAsync();
                        try
                        {
                            T? data = JsonSerializer.Deserialize<T>(responseContent, serializerOptions);
                            return data;
                        } catch(JsonException)
                        {
                            throw new Exception("Problem Json deserializing response content.");
                        }
                    case HttpStatusCode.BadRequest:
                        throw new WebException($"The route {route} was a bad request.");
                    case HttpStatusCode.Unauthorized:
                        throw new WebException($"The route {route} was unauthorized.");
                    case >= HttpStatusCode.InternalServerError:
                        throw new WebException($"The route {route} returned an internal server error.");    
                    default:
                        throw new WebException($"The route {route} returned an unexpected status code.");
                }
            }
            catch {  throw new WebException($"The route {route} could not be reached."); }
        }

        protected async Task<T?> PutItem<T>(string route, T item) where T : class
        {
            try
            {
                Uri uri = new Uri($"{route}", UriKind.RelativeOrAbsolute); // create uri from route
                var serializerOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                };
                StringContent content = null!;

                if(item != null)
                {
                    string json = JsonSerializer.Serialize<T>(item, serializerOptions);
                    content = new StringContent(json, Encoding.UTF8, "application/json");
                }
                HttpResponseMessage response = await HttpClient.PutAsync(uri, content); // put call

                switch(response.StatusCode)
                {
                    case HttpStatusCode.OK:
                        string responseContent = await response.Content.ReadAsStringAsync();
                        try
                        {
                            T? data = JsonSerializer.Deserialize<T>(responseContent, serializerOptions);
                            return data;
                        }
                        catch (JsonException)
                        {
                            throw new Exception("Problem Json deserializing response content.");
                        }
                    case HttpStatusCode.BadRequest:
                        throw new WebException($"The route {route} was a bad request.");
                    case HttpStatusCode.Unauthorized:
                        throw new WebException($"The route {route} was unauthorized.");
                    case HttpStatusCode.NotFound:
                        throw new WebException($"The route {route} was not found.");
                    case HttpStatusCode.InternalServerError:
                        throw new WebException($"The route {route} returned an internal server error.");
                    default:
                        return item;
                }
            }
            catch { throw new WebException($"The route {route} could not be reached."); }
        }

        protected async Task<bool> DeleteItem(string route)
        {
            try
            {
                Uri uri = new Uri($"{route}", UriKind.RelativeOrAbsolute); // create uri from route
                HttpResponseMessage response = await HttpClient.DeleteAsync(uri); // delete call
                switch (response.StatusCode)
                {
                    case HttpStatusCode.OK:
                        return true;
                    case HttpStatusCode.BadRequest:
                        throw new WebException($"The route {route} was a bad request.");
                    case HttpStatusCode.Unauthorized:
                        throw new WebException($"The route {route} was unauthorized.");
                    case HttpStatusCode.NotFound:
                        throw new WebException($"The route {route} was not found.");
                    case HttpStatusCode.InternalServerError:
                        throw new WebException($"The route {route} returned an internal server error.");
                    default:
                        return false;
                }
            }
            catch { throw new WebException($"The route {route} could not be reached."); }
        }
    }
}
