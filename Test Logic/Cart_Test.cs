using Newtonsoft.Json;
using Swag_Labs.Configuration_Files;
using Swag_Labs.Page_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swag_Labs.Test_Logic
{
    public class Cart_Test : Config
    {
        public dynamic GetTestDataFromJson()
        {
            // Read the JSON file and parse it as dynamic
            string jsonFilePath = "C:\\Users\\Kartik\\source\\repos\\Swag_Labs_Website\\Utility Files\\Checkout_Data.json";
            string jsonData = File.ReadAllText(jsonFilePath);
            return JsonConvert.DeserializeObject(jsonData);
        }

        public void Cart_Module()
        {
            // Get the test data from the JSON file
            dynamic testData = GetTestDataFromJson();

            foreach (var data in testData)
            {
                string fname = data.FirstName;
                string lname = data.LastName;
                string zip = data.ZipCode;

                Cart cart = new Cart(_driver);
                cart.Cart_Info(fname,lname,zip);

            }
        }
    }
}
