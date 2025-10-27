using System.Collections.Generic;

namespace AgriculturalBankOfNigeria
{
    // Holds all accounts in memory (shared globally)
    public static class Bank
    {
        public static List<Account> Accounts { get; set; } = new List<Account>();
    }
}
