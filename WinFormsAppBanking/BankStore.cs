using System.Text.Json;
using static WinFormsAppBanking.CurrentAccounts;

public static class BankStore
{
    private static readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "accounts.json");
    private static readonly JsonSerializerOptions opts = new JsonSerializerOptions { WriteIndented = true };
    public static List<Account> Accounts { get; private set; } = new List<Account>();

    public static void Load()
    {
        try
        {
            if (!File.Exists(filePath)) { Accounts = new List<Account>(); return; }
            var json = File.ReadAllText(filePath);
            var raw = JsonSerializer.Deserialize<List<AccountDto>>(json, opts) ?? new List<AccountDto>();
            Accounts = raw.Select(static dto =>
            {
                Account a = dto.Type switch
                {
                    "Savings" => new SavingsAccount(),
                    "Current" => new CurrentAccount(),
                    _ => null
                };
                if (a != null)
                {
                    a.AccountNumber = dto.AccountNumber;
                    a.Name = dto.Name;
                    a.Pin = dto.Pin;
                    a.Balance = dto.Balance;
                    a.Created = dto.Created;
                    a.Transactions = dto.Transactions ?? new List<string>();
                }
                return a;
            }).Where(static a => a != null).ToList();
        }
        catch
        {
            Accounts = new List<Account>();
        }
    }

    public static void Save()
    {
        try
        {
            var dto = Accounts.Select(AccountDto.FromAccount).ToList();
            var json = JsonSerializer.Serialize(dto, opts);
            File.WriteAllText(filePath, json);
        }
        catch
        {
            // best-effort
        }
    }

    public static Account Create(string name, string pin, string type)
    {
        Account a = type.ToLower() switch
        {
            "savings" => new SavingsAccount(name, pin),
            "current" => new CurrentAccount(name, pin),
            _ => throw new ArgumentException("Invalid account type")
        };
        Accounts.Add(a);
        Save();
        return a;
    }

    public static Account FindByNumber(string accountNumber)
    {
        return Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
    }

    internal static Account Login(string accountNumber, string pin)
    {
        var account = FindByNumber(accountNumber);
        if (account != null && account.Pin == pin)
        {
            return account;
        }
        return null;
    }
}