using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniHttpServer.Framework.Attributes
{

    public class POSTAttribute : Attribute
    {
        public string Route { get; init; }

        public POSTAttribute(string route)
        {
            Route = route;
        }

    }




}
