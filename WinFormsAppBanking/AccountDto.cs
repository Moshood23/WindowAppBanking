public class AccountDto
{
    public string Type { get; set; }
    public string AccountNumber { get; set; }
    public string Name { get; set; }
    public string Pin { get; set; }
    public decimal Balance { get; set; }
    public DateTime Created { get; set; }
    public List<string> Transactions { get; set; }
    public static AccountDto FromAccount(Account a) => new AccountDto
    {
        Type = a is SavingsAccount ? "Savings" : "Current",
        AccountNumber = a.AccountNumber,
        Name = a.Name,
        Pin = a.Pin,
        Balance = a.Balance,
        Created = a.Created,
        Transactions = a.Transactions
    };

    internal object ToAccount()
    {
        throw new NotImplementedException();
    }
}