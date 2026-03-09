using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WebUpgradeTest;

namespace FountionAutoTest.升级
{
    public class UpgradeClass
    {
        WebUpgradeClass webUpgrade = new WebUpgradeClass();
        public bool UpgradeTest(string upfile, int timeout, string url, string driverpath, out string errorlist )
        {
            Trace.WriteLine("UpgradeTest!!!!!!!!!!!!!");
            return webUpgrade.WebUpgrade(upfile, timeout, url, driverpath, out errorlist);
        }
    }
}
