using Swag_Labs.Configuration_Files;
using Swag_Labs.Test_Cases;
using Swag_Labs.Test_Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swag_Labs.Test_Suites
{
    [TestFixture]

    [Category("Test Suites")]
    [Author("Kartik")]
    public class Suites : Config
        {
            [Test, Order(1)]

            public void Login()
            {
                Login_Test log = new Login_Test();
                log.Login_Module();
            }

            [Test, Order(2)]
            public void Dashboard()
            {
                Dashboard_Test dashboard = new Dashboard_Test();
                dashboard.Dashboard_Module();
            }

            [Test, Order(3)]
            public void Cart()
            {
                Cart_Test cart = new Cart_Test();
                cart.Cart_Module();
            }
    }
}
