using Newtonsoft.Json;
using Swag_Labs.Configuration_Files;
using Swag_Labs.Page_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swag_Labs.Test_Cases
{
    public class Login_Test : Config
    {
        public dynamic GetTestDataFromJson()
        {
            // Read the JSON file and parse it as dynamic
            string jsonFilePath = "C:\\Users\\Kartik\\source\\repos\\Swag_Labs_Website\\Utility Files\\Login_Data.json";
            string jsonData = File.ReadAllText(jsonFilePath);
            return JsonConvert.DeserializeObject(jsonData);
        }

        public void Login_Module()
        {
            // Get the test data from the JSON file
            dynamic testData = GetTestDataFromJson();

            foreach (var data in testData)
            {
                string username = data.UserName;
                string password = data.Password;

                Login log = new Login(_driver);
                log.Login_Info(username, password);

            }
        }
    }
}
