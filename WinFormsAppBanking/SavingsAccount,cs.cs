public class SavingsAccount : Account
{
    public override decimal AnnualInterestPercent => 5m;
    public SavingsAccount() { }
    public SavingsAccount(string name, string pin) : base(name, pin) { }
}
