using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SalesManagerNetCore.Models
{
    public class DbInfo
    {
        public static string ConnectionString
        {
            get
            {
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json");
                var config = builder.Build();
                return config.GetConnectionString("SalesManagerDB");
            }
        }
        public static int ItemPage
        {
            get
            {
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json");
                var config = builder.Build();
                return Convert.ToInt32(config["ItemPage"]);
            }
        }
        public static int TimeOut
        {
            get
            {
                return 60000;
            }
        }
    }
}
