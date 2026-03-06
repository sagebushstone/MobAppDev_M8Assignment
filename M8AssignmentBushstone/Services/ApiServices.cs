using M8AssignmentBushstone.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M8AssignmentBushstone.Services
{
    public class ApiServices
    {
        public async Task<Root> GetNews(string categoryName) 
        {
            var httpClient = new HttpClient();
            var response = await httpClient.GetStringAsync($"https://gnews.io/api/v4/top-headlines?category={categoryName.ToLower()}&lang=en&apikey=aca6091f815237b737c64153c21a66d5");
            return JsonConvert.DeserializeObject<Root>(response);
        }
    }
}
