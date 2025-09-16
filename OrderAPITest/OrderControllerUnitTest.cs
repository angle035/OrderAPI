using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Hosting;

namespace OrderAPITest
{
    [TestClass]
    public class OrderControllerUnitTest 
    {
        private string  orderURL= "http://localhost:5140/api/Order";
        [TestMethod]
        public async Task GetOrdersTest()
        {

            HttpClient client = new HttpClient();
            //string url = "http://localhost:5140/api/Order";
            HttpResponseMessage res = await client.GetAsync(orderURL);
            string resContent = await res.Content.ReadAsStringAsync();
            JsonDocument jsonDoc = JsonDocument.Parse(resContent);
            JsonElement root = jsonDoc.RootElement;
            
            Assert.IsTrue(root.GetArrayLength() >= 0);
            Guid orderID = root[0].GetProperty("orderID").GetGuid();
            string customerName = root[0].GetProperty("customerName").GetString();
            DateTime createdAt = root[0].GetProperty("createdAt").GetDateTime();
            Assert.IsInstanceOfType(orderID, typeof(Guid));
            Assert.IsInstanceOfType(customerName, typeof(string));
            //Assert.IsTrue(orderID.ToString() == "3fa85f64-5717-4562-b3fc-2c963f66afa6");
        }

        [TestMethod]
        public async Task PostOrdersTest()
        {

            HttpClient client = new HttpClient();
            Guid orderGUID = new Guid();
            orderGUID = Guid.NewGuid();
            Guid productGUID = new Guid();
            productGUID = Guid.NewGuid();
            string strCustomerName = "testcustomerName";
            //string url = "http://localhost:5140/api/Order";
           

            var payload = $@"{{
            ""orderID"": ""{orderGUID.ToString()}"",
                  ""customerName"": ""{strCustomerName}"",
                  ""createdAt"": ""2025-09-16T10:03:13.807Z"",
                  ""items"": [
                    {{
                ""productID"": ""{productGUID.ToString()}"",
                      ""quantity"": 0
                    }}
                  ]
                 }}";
            StringContent strContntent = new StringContent(payload, Encoding.UTF8, "application/json");
            HttpResponseMessage res = await client.PostAsync(orderURL, strContntent);
            string resContent = await res.Content.ReadAsStringAsync();
            JsonDocument jsonDoc = JsonDocument.Parse(resContent);
            JsonElement root = jsonDoc.RootElement;
            ;
            //Assert.IsTrue(root.GetArrayLength() >= 0);
            Guid orderID = root.GetProperty("orderID").GetGuid();
            string customerName = root.GetProperty("customerName").GetString();
            DateTime createdAt = root.GetProperty("createdAt").GetDateTime();
            Assert.IsInstanceOfType(orderID, typeof(Guid));
            Assert.IsInstanceOfType(customerName, typeof(string));
            Assert.IsTrue(orderID.ToString() == orderGUID.ToString());
            Assert.IsTrue(customerName.ToString() == strCustomerName);
        }
    }
}
