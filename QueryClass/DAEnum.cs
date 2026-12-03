using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DeviceIntegration.DAL
{
    enum DAEnum : int
    {
        Sqlserver = 1,
        Oracle = 2,
        MySql = 3,
        Access = 4,
        Sqlite = 5,
        Odbc = 6,
        WebService = 7
    };
}
