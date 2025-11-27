using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    internal class CreateBooking
    {
        static void Main(string[] args)
        {
            var bookingdetails = new bookingDetails
            {
                firstname = "Jim",
                lastname = "Brown",
                totalprice = 111,
                depositpaid = true,
                bookingdates = new BookingDates
                {
                    checkin = new DateTime(2018, 1, 1),
                    checkout = new DateTime(2019, 1, 1)
                },
                additionalneeds = "Breakfast"
            };

            var client = new HttpClient();
            client.BaseAddress = new Uri("https://restful-booker.herokuapp.com/");
            client.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            var jsonObject = JsonSerializer.Serialize(bookingdetails);
            var content = new StringContent(jsonObject, Encoding.UTF8, "application/json");
            var response = client.PostAsync("booking", content).Result;
            var responseContent = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(responseContent);

        }
    }
}
