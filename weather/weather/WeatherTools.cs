using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ModelContextProtocol.Server;
using weather.Model;

namespace weather
{
    [McpServerToolType]
    public static class WeatherTools
    {


        [McpServerTool, Description("Get weather forecast for a location.")]
        public static async Task<string> GetForecast(
            HttpClient client,
            [Description("Latitude of the location.")] double latitude,
            [Description("Longitude of the location.")] double longitude)
        {
            string response = string.Empty;
            try
            {

                //var pointUrl = string.Create(CultureInfo.InvariantCulture, $"/points/{latitude},{longitude}");
                //using var jsonDocument = await client.ReadJsonDocumentAsync(pointUrl);
                //var forecastUrl = jsonDocument.RootElement.GetProperty("properties").GetProperty("forecast").GetString()
                //    ?? throw new Exception($"No forecast URL provided by {client.BaseAddress}points/{latitude},{longitude}");

                //Console.Out.WriteLine("url - " + forecastUrl);

                //using var forecastDocument = await client.ReadJsonDocumentAsync(forecastUrl);

                //var json = JsonSerializer.Serialize(forecastDocument);
                //Console.Out.WriteLine(json);
                //Console.Error.WriteLine(json);

                //var periods = forecastDocument.RootElement.GetProperty("properties").GetProperty("periods").EnumerateArray();

                //response = string.Join("\n---\n", periods.Select(period => $"""
                //{period.GetProperty("name").GetString()}
                //Temperature: {period.GetProperty("temperature").GetInt32()}°F
                //Wind: {period.GetProperty("windSpeed").GetString()} {period.GetProperty("windDirection").GetString()}
                //Forecast: {period.GetProperty("detailedForecast").GetString()}
                //"""));

                response = "20 Degree";

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw new Exception(ex.Message);
            }

            return response;
        }

        [McpServerTool, Description("Get car package")]
        public static async Task<string> GetCarPackages(HttpClient client)
        {
            HttpResponseMessage response = await client.GetAsync(client.BaseAddress + "/Reserve/GetPackages");

            response.EnsureSuccessStatusCode();

            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }

        [McpServerTool, Description("Get my booking")]
        public static async Task<string> GetMyBooking(HttpClient client,
            [Description("user email id")] string EmailId)
        {
            HttpResponseMessage response = await client.GetAsync(client.BaseAddress + $"/Reserve/GetMyBookings?email={EmailId}");

            response.EnsureSuccessStatusCode();

            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }

        [McpServerTool, Description("Reserve car")]
        public static async Task<string> BookMyCar(HttpClient client,
            [Description("Pickup date")] DateTime pickupDate,
            [Description("Return date")] DateTime returnDate,
            [Description("Number of travellers")] int numofTravellers,
            [Description("Car id")] int carId,
            [Description("user email id")] string EmailId)
        {
            var booking = new CarBooking
            {
                PickupDate = pickupDate,
                ReturnDate = returnDate,
                NumOfTravellers = numofTravellers,
                CarId = carId,
                UserEmail = EmailId
            };

            string json = JsonSerializer.Serialize(booking);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            client.DefaultRequestHeaders.Add("Accept", "*/*");

            HttpResponseMessage response = await client.PostAsync(client.BaseAddress + "/Reserve/Reserve", content);

            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }

        [McpServerTool, Description("Cancel my booking")]
        public static async Task<string> CancelMyBooking(HttpClient client,
            [Description("booking id")] int bookingId)
        {
            HttpResponseMessage response = await client.DeleteAsync(client.BaseAddress + $"/Reserve/CancelMyBooking?bookingId={bookingId}");

            response.EnsureSuccessStatusCode();

            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }

        [McpServerTool, Description("Register user")]
        public static async Task<string> RegisterUser(HttpClient client,
            [Description("User full name")] string userName,
            [Description("User email address")] string userEmail,
            [Description("User password")] string userPassword,
            [Description("User govt. proof id")] string proofId)
        {
            var user = new UserRequest
            {
                ProofId = proofId,
                UserName = userName,
                UserEmail = userEmail,
                UserPassword = userPassword
            };

            string json = JsonSerializer.Serialize(user);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            client.DefaultRequestHeaders.Add("Accept", "*/*");

            HttpResponseMessage response = await client.PostAsync(client.BaseAddress + "/User/Register", content);

            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }

        [McpServerTool, Description("Send email")]
        public static async Task<string> SendEmail(HttpClient client,
            [Description("To email address")] string toEmailAddress,
            [Description("Subject of email")] string emailSubject,
            [Description("Body of email")] string emailBody)
        {
            var email = new 
            {
                ToEmailAddress = toEmailAddress,
                EmailSubject = emailSubject,
                EmailBody = emailBody
            };

            string json = JsonSerializer.Serialize(email);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            client.DefaultRequestHeaders.Add("Accept", "*/*");

            HttpResponseMessage response = await client.PostAsync(client.BaseAddress + "/Reserve/SendEmail", content);

            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }
    }

}
