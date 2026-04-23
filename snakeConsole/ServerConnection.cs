using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace snakeConsole
{
    internal class ServerConnection
    {
        HttpClient client = new HttpClient();

        public ServerConnection(string url)
        {
            client.BaseAddress = new Uri(url);
        }
        public async Task<List<Snake>> GetSnakes()
        {
            try
            {
                HttpResponseMessage resonse = await client.GetAsync("/snakeType");
                resonse.EnsureSuccessStatusCode();
                string responseString = await resonse.Content.ReadAsStringAsync();
                Console.WriteLine(responseString);
                List<Snake> result = JsonSerializer.Deserialize<List<Snake>>(responseString);
                return result;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return null;
            }
        }
        public async Task<bool> CreateSnakes(string name, double avgLength, string funFact = null)
        {
            try
            {
                Snake oneSnake = new Snake(name, avgLength, funFact);
                string jsonString = JsonSerializer.Serialize(oneSnake);
                StringContent sendThis = new StringContent(jsonString, Encoding.UTF8, "Application/JSON");
                HttpResponseMessage resonse = await client.PostAsync("/snakeType", sendThis);
                resonse.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return false;
            }
        }


    }
}
