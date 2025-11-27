using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class getBookingIds
    {

        static async Task Main()
        {
            var client = new HttpClient();
            string response = await client.GetStringAsync("https://restful-booker.herokuapp.com/booking");
            Console.WriteLine(response);        
        }
    }
}
