using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsAppBanking
{
    internal class CurrentAccounts
    {
        public static object Accounts { get; internal set; }

        public class CurrentAccount : Account
        {
            public override decimal AnnualInterestPercent => 1m;
            public CurrentAccount() { }
            public CurrentAccount(string name, string pin) : base(name, pin) { }
        }
    }
}
