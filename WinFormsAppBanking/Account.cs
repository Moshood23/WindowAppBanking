using System.Security.Cryptography;

public abstract class Account
{
    public string AccountNumber { get; set; } = "";
    public string Name { get; set; } = "";
    public string Pin { get; set; } = "";
    public decimal Balance { get; set; } = 0m;
    public DateTime Created { get; set; } = DateTime.Now;
    public List<string> Transactions { get; set; } = new List<string>();

    public abstract decimal AnnualInterestPercent { get; }

    protected Account() { }

    protected Account(string name, string pin)
    {
        Name = name;
        Pin = pin;
        AccountNumber = GenerateAccountNumber();
        Balance = 0m;
        Created = DateTime.Now;
        AddTransaction("Account created.");
    }

    private static string GenerateAccountNumber()
    {
        Span<char> c = stackalloc char[10];
        c[0] = (char)('0' + RandomNumberGenerator.GetInt32(1, 10));
        for (int i = 1; i < 10; i++) c[i] = (char)('0' + RandomNumberGenerator.GetInt32(0, 10));
        return new string(c);
    }

    protected void AddTransaction(string text)
    {
        var entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} — {text}";
        Transactions.Insert(0, entry);
        if (Transactions.Count > 10) Transactions.RemoveAt(Transactions.Count - 1);
    }

    public void Deposit(decimal amount)
    {
        Balance += amount;
        AddTransaction($"Deposit ₦{amount:n2}. New balance ₦{Balance:n2}");
    }

    public bool Withdraw(decimal amount)
    {
        if (amount > Balance) return false;
        Balance -= amount;
        AddTransaction($"Withdraw ₦{amount:n2}. New balance ₦{Balance:n2}");
        return true;
    }

    public bool TransferTo(Account receiver, decimal amount)
    {
        if (receiver == null) return false;
        if (amount > Balance) return false;
        Balance -= amount;
        receiver.Balance += amount;
        AddTransaction($"Transfer ₦{amount:n2} to {receiver.Name} ({receiver.AccountNumber}). New balance ₦{Balance:n2}");
        receiver.AddTransaction($"Received ₦{amount:n2} from {Name} ({AccountNumber}). New balance ₦{receiver.Balance:n2}");
        return true;
    }

    public decimal ApplyMonthlyInterest()
    {
        if (AnnualInterestPercent <= 0) return 0m;
        var monthlyRate = AnnualInterestPercent / 100m / 12m;
        var interest = Math.Round(Balance * monthlyRate, 2);
        if (interest != 0m)
        {
            Balance += interest;
            AddTransaction($"Interest ₦{interest:n2} credited. New balance ₦{Balance:n2}");
        }
        return interest;
    }
}