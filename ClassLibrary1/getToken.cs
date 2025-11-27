using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text;
using System.Text.Json;

namespace ClassLibrary1
{
    internal class getToken
    {
        static void Main(string[] args)
        {
            var credentials = new Creds
            {
                username = "admin",
                password = "password123"
            };

            var client = new HttpClient();
            client.BaseAddress = new Uri("https://restful-booker.herokuapp.com/");
            var jsonObject=JsonSerializer.Serialize(credentials);
            var content = new StringContent(jsonObject,Encoding.UTF8, "application/json");
            var response= client.PostAsync("auth",content).Result;
            var responseContent = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(responseContent);

     
        }

        
       
    }
}
