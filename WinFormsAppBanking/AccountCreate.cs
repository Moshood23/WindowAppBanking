using WinFormsAppBanking;
using static WinFormsAppBanking.CurrentAccounts;

public static class AccountFactory
{
    public static Account Create(string name, string pin, string type)
    {
        Account a = type.ToLower() switch
        {
            "savings" => new SavingsAccount(name, pin),
            "current" => new CurrentAccount(name, pin),
            _ => throw new ArgumentException("Invalid account type")
        };
        {
            // Fix: Cast Accounts to the correct collection type before calling Add
            if (CurrentAccounts.Accounts is IList<Account> accountList)
            {
                accountList.Add(a);
            }
            else
            {
                throw new InvalidOperationException("Accounts is not a valid account list.");
            }
            Save();
            return a;
        }
    }

    private static void Save()
    {
        throw new NotImplementedException();
    }
}