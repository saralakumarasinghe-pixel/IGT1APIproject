using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    internal class getBooking
    {
        static async Task Main()
        {
            var client = new HttpClient();
            string response = await client.GetStringAsync(" https://restful-booker.herokuapp.com/booking/2815");
            Console.WriteLine(response);
        }
       
    }
}
