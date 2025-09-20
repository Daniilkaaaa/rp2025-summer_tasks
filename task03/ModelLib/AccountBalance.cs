namespace ModelLib;

public class AccountBalance
{
    public AccountBalance(decimal bonuses = 0, decimal maxOverdraft = 0)
    {
        if (bonuses < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxOverdraft), "Bonuses amount cannot be negative");
        }

        if (maxOverdraft < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxOverdraft), "Maximum overdraft cannot be negative");
        }

        Funds = 0;
        Bonuses = bonuses;
        CurrentOverdraft = 0;
        MaxOverdraft = maxOverdraft;
    }

    public decimal Funds { get; private set; }

    public decimal Bonuses { get; private set; }

    public decimal CurrentOverdraft { get; private set; }


    public decimal MaxOverdraft { get; private set; }

    public void AddFunds(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Added funds must be positive");
        }

        decimal closedOverdraft = Math.Min(CurrentOverdraft, amount);
        decimal addedFunds = amount - closedOverdraft;

        CurrentOverdraft -= closedOverdraft;
        Funds += addedFunds;
    }

    public void AddBonuses(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Added bonuses must be positive");
        }

        Bonuses += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawn amount must be positive");
        }

        decimal availableAmount = Bonuses + Funds + (MaxOverdraft - CurrentOverdraft);
        if (amount > availableAmount)
        {
            throw new InvalidOperationException("Insufficient funds to withdraw");
        }

        decimal spentBonuses = Math.Min(Bonuses, amount);
        decimal spentFunds = Math.Min(Funds, amount - spentBonuses);
        decimal addedOverdraft = amount - spentBonuses - spentFunds;

        Bonuses -= spentBonuses;
        Funds -= spentFunds;
        CurrentOverdraft += addedOverdraft;
    }
}