namespace UAT_6th_Class;

// ==========================================
// CHALLENGE 2: SAVINGS ACCOUNT CLASS
// ==========================================
// Represents a single savings account held by a customer.
// A Customer can hold multiple SavingsAccount objects using a List<SavingsAccount>.
public class SavingsAccount(string accountNumber, decimal initialBalance)
{
    // Auto-implemented properties (decimal is used for currency precision)
    public string AccountNumber { get; set; } = accountNumber;
    public decimal Balance { get; set; } = initialBalance;

    // Method to deposit money into this account
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
        }
    }

    // Method returning a readable summary of the account
    public string GetSummary()
    {
        return $"Account {AccountNumber}: £{Balance:N2}";
    }
}

