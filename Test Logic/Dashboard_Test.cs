using Swag_Labs.Configuration_Files;
using Swag_Labs.Page_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swag_Labs.Test_Logic
{
    public class Dashboard_Test : Config
    {
        public void Dashboard_Module()
        {
            Dashboard dash = new Dashboard(_driver);
            dash.Dashboard_Info();
        }
    }
}
