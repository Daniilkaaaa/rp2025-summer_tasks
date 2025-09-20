namespace ModelLib.Tests;

public class AccountBalanceTests
{
    public static TheoryData<decimal, decimal, decimal, decimal, decimal, decimal> CanSpendSomeInitialBonusesData => new()
    {
        { 750.00m, 600.00m, 0.00m, 150.00m, 0.00m, 0.00m },
        { 500.00m, 250.00m, 0.00m, 250.00m, 0.00m, 0.00m },
        { 1000.00m, 500.00m, 0.00m, 500.00m, 0.00m, 0.00m },
    };

    public static TheoryData<decimal, decimal, decimal, decimal, decimal, decimal> CanSpendAllInitialBonusesData => new()
    {
        { 1000.00m, 1000.00m, 0.00m, 0.00m, 0.00m, 0.00m },
        { 500.00m, 500.00m, 0.00m, 0.00m, 0.00m, 0.00m },
        { 250.00m, 250.00m, 0.00m, 0.00m, 0.00m, 0.00m },
    };

    public static TheoryData<decimal, decimal> CannotSpendMoreThanInitialBonusesData => new()
    {
        { 999.00m, 1000.00m },
        { 500.00m, 501.00m },
        { 100.00m, 101.00m },
    };

    public static TheoryData<decimal, decimal, decimal, decimal, decimal, decimal, decimal> CanSpendBonusesAfterAddingFundsData => new()
    {
        { 999.00m, 500.00m, 1000.00m, 499.00m, 0.00m, 0.00m, 0.00m },
        { 500.00m, 300.00m, 700.00m, 100.00m, 0.00m, 0.00m, 0.00m },
        { 200.00m, 100.00m, 250.00m, 50.00m, 0.00m, 0.00m, 0.00m },
    };

    public static TheoryData<decimal, decimal, decimal, decimal, decimal, decimal, decimal, decimal> SpendingBonusesAndFundsData => new()
    {
        { 999.00m, 100.00m, 500.00m, 1000.00m, 499.00m, 0.00m, 0.00m, 100.00m },
        { 500.00m, 50.00m, 200.00m, 600.00m, 100.00m, 0.00m, 0.00m, 50.00m },
        { 200.00m, 100.00m, 100.00m, 250.00m, 50.00m, 0.00m, 0.00m, 100.00m },
    };

    public static TheoryData<decimal, decimal, decimal, decimal, decimal, decimal, decimal> CanUseOverdraftData => new()
    {
        { 200.00m, 100.00m, 250.00m, 0.00m, 0.00m, 50.00m, 100.00m },
        { 100.00m, 50.00m, 120.00m, 0.00m, 0.00m, 20.00m, 50.00m },
        { 50.00m, 25.00m, 60.00m, 0.00m, 0.00m, 10.00m, 25.00m },
    };

    public static TheoryData<decimal, decimal, decimal, decimal, decimal, decimal, decimal, decimal> CanAddFundsToCloseOverdraftData => new()
    {
        { 200.00m, 100.00m, 250.00m, 100.00m, 50.00m, 0.00m, 0.00m, 100.00m },
        { 100.00m, 50.00m, 120.00m, 50.00m, 30.00m, 0.00m, 0.00m, 50.00m },
        { 50.00m, 25.00m, 60.00m, 25.00m, 15.00m, 0.00m, 0.00m, 25.00m },
    };

    public static TheoryData<decimal, decimal, decimal, decimal, decimal, decimal, decimal, decimal, decimal> CanAddBonusesAndSpendThemBeforeFundsData => new()
{
    { 200.00m, 150.00m, 250.00m, 100.00m, 80.00m, 100.00m, 20.00m, 0.00m, 0.00m }, 
    { 100.00m, 75.00m, 150.00m, 50.00m, 40.00m, 25.00m, 10.00m, 0.00m, 0.00m }, 
    { 50.00m, 25.00m, 60.00m, 20.00m, 15.00m, 15.00m, 5.00m, 0.00m, 0.00m },
};

    public static TheoryData<decimal, decimal, decimal, decimal, decimal, decimal, decimal, decimal> AddedBonusesDoNotAffectOverdraftData => new()
    {
        { 200.00m, 100.00m, 250.00m, 100.00m, 0.00m, 100.00m, 50.00m, 100.00m },
        { 100.00m, 50.00m, 120.00m, 50.00m, 0.00m, 50.00m, 20.00m, 50.00m },
        { 50.00m, 25.00m, 60.00m, 25.00m, 0.00m, 25.00m, 10.00m, 25.00m },
    };

    public static TheoryData<decimal, decimal, decimal> CannotAddNegativeFundsData => new()
    {
        { 200.00m, 100.00m, -50.00m },
        { 100.00m, 50.00m, -25.00m },
        { 50.00m, 25.00m, -10.00m },
    };

    public static TheoryData<decimal, decimal, decimal> CannotAddNegativeBonusesData => new()
    {
        { 200.00m, 100.00m, -50.00m },
        { 100.00m, 50.00m, -25.00m },
        { 50.00m, 25.00m, -10.00m },
    };

    public static TheoryData<decimal, decimal, decimal> CannotWithdrawNegativeAmountData => new()
    {
        { 200.00m, 100.00m, -50.00m },
        { 100.00m, 50.00m, -25.00m },
        { 50.00m, 25.00m, -10.00m },
    };

    [Theory]
    [MemberData(nameof(CanSpendSomeInitialBonusesData))]
    public void Can_spend_some_initial_bonuses(decimal initialBonuses, decimal withdrawAmount, decimal expectedFunds, decimal expectedBonuses, decimal expectedCurrentOverdraft, decimal expectedMaxOverdraft)
    {
        AccountBalance balance = new(bonuses: initialBonuses);
        balance.Withdraw(withdrawAmount);

        Assert.Equal(expectedFunds, balance.Funds);
        Assert.Equal(expectedBonuses, balance.Bonuses);
        Assert.Equal(expectedCurrentOverdraft, balance.CurrentOverdraft);
        Assert.Equal(expectedMaxOverdraft, balance.MaxOverdraft);
    }

    [Theory]
    [MemberData(nameof(CanSpendAllInitialBonusesData))]
    public void Can_spend_all_initial_bonuses(decimal initialBonuses, decimal withdrawAmount, decimal expectedFunds, decimal expectedBonuses, decimal expectedCurrentOverdraft, decimal expectedMaxOverdraft)
    {
        AccountBalance balance = new(bonuses: initialBonuses);
        balance.Withdraw(withdrawAmount);

        Assert.Equal(expectedFunds, balance.Funds);
        Assert.Equal(expectedBonuses, balance.Bonuses);
        Assert.Equal(expectedCurrentOverdraft, balance.CurrentOverdraft);
        Assert.Equal(expectedMaxOverdraft, balance.MaxOverdraft);
    }

    [Theory]
    [MemberData(nameof(CannotSpendMoreThanInitialBonusesData))]
    public void Cannot_spend_more_than_initial_bonuses(decimal initialBonuses, decimal withdrawAmount)
    {
        AccountBalance balance = new(bonuses: initialBonuses);
        Assert.Throws<InvalidOperationException>(() => balance.Withdraw(withdrawAmount));
    }

    [Theory]
    [MemberData(nameof(CanSpendBonusesAfterAddingFundsData))]
    public void Can_spend_bonuses_after_adding_funds(decimal initialBonuses, decimal addFundsAmount, decimal withdrawAmount, decimal expectedFunds, decimal expectedBonuses, decimal expectedCurrentOverdraft, decimal expectedMaxOverdraft)
    {
        AccountBalance balance = new(bonuses: initialBonuses);
        balance.AddFunds(addFundsAmount);
        balance.Withdraw(withdrawAmount);

        Assert.Equal(expectedFunds, balance.Funds);
        Assert.Equal(expectedBonuses, balance.Bonuses);
        Assert.Equal(expectedCurrentOverdraft, balance.CurrentOverdraft);
        Assert.Equal(expectedMaxOverdraft, balance.MaxOverdraft);
    }

    [Theory]
    [MemberData(nameof(SpendingBonusesAndFundsData))]
    public void Spending_bonuses_and_funds_does_not_change_overdraft(decimal initialBonuses, decimal maxOverdraft, decimal addFundsAmount, decimal withdrawAmount, decimal expectedFunds, decimal expectedBonuses, decimal expectedCurrentOverdraft, decimal expectedMaxOverdraft)
    {
        AccountBalance balance = new(bonuses: initialBonuses, maxOverdraft: maxOverdraft);
        balance.AddFunds(addFundsAmount);
        balance.Withdraw(withdrawAmount);

        Assert.Equal(expectedFunds, balance.Funds);
        Assert.Equal(expectedBonuses, balance.Bonuses);
        Assert.Equal(expectedCurrentOverdraft, balance.CurrentOverdraft);
        Assert.Equal(expectedMaxOverdraft, balance.MaxOverdraft);
    }

    [Theory]
    [MemberData(nameof(CanUseOverdraftData))]
    public void Can_use_overdraft_when_all_bonuses_spent(decimal initialBonuses, decimal maxOverdraft, decimal withdrawAmount, decimal expectedFunds, decimal expectedBonuses, decimal expectedCurrentOverdraft, decimal expectedMaxOverdraft)
    {
        AccountBalance balance = new(bonuses: initialBonuses, maxOverdraft: maxOverdraft);
        balance.Withdraw(withdrawAmount);

        Assert.Equal(expectedFunds, balance.Funds);
        Assert.Equal(expectedBonuses, balance.Bonuses);
        Assert.Equal(expectedCurrentOverdraft, balance.CurrentOverdraft);
        Assert.Equal(expectedMaxOverdraft, balance.MaxOverdraft);
    }

    [Theory]
    [MemberData(nameof(CanAddFundsToCloseOverdraftData))]
    public void Can_add_funds_to_close_overdraft(decimal initialBonuses, decimal maxOverdraft, decimal withdrawAmount, decimal addFundsAmount, decimal expectedFunds, decimal expectedBonuses, decimal expectedCurrentOverdraft, decimal expectedMaxOverdraft)
    {
        AccountBalance balance = new(bonuses: initialBonuses, maxOverdraft: maxOverdraft);
        balance.Withdraw(withdrawAmount);
        balance.AddFunds(addFundsAmount);

        Assert.Equal(expectedFunds, balance.Funds);
        Assert.Equal(expectedBonuses, balance.Bonuses);
        Assert.Equal(expectedCurrentOverdraft, balance.CurrentOverdraft);
        Assert.Equal(expectedMaxOverdraft, balance.MaxOverdraft);
    }

    [Theory]
    [MemberData(nameof(CanAddBonusesAndSpendThemBeforeFundsData))]
    public void Can_add_bonuses_and_spend_them_before_funds(decimal initialBonuses, decimal addFundsAmount, decimal firstWithdrawAmount, decimal addBonusesAmount, decimal secondWithdrawAmount, decimal expectedFunds, decimal expectedBonuses, decimal expectedCurrentOverdraft, decimal expectedMaxOverdraft)
    {
        AccountBalance balance = new(bonuses: initialBonuses);
        balance.AddFunds(addFundsAmount);
        balance.Withdraw(firstWithdrawAmount);
        balance.AddBonuses(addBonusesAmount);
        balance.Withdraw(secondWithdrawAmount);

        Assert.Equal(expectedFunds, balance.Funds);
        Assert.Equal(expectedBonuses, balance.Bonuses);
        Assert.Equal(expectedCurrentOverdraft, balance.CurrentOverdraft);
        Assert.Equal(expectedMaxOverdraft, balance.MaxOverdraft);
    }

    [Theory]
    [MemberData(nameof(AddedBonusesDoNotAffectOverdraftData))]
    public void Added_bonuses_do_not_affect_overdraft(decimal initialBonuses, decimal maxOverdraft, decimal withdrawAmount, decimal addBonusesAmount, decimal expectedFunds, decimal expectedBonuses, decimal expectedCurrentOverdraft, decimal expectedMaxOverdraft)
    {
        AccountBalance balance = new(bonuses: initialBonuses, maxOverdraft: maxOverdraft);
        balance.Withdraw(withdrawAmount);
        balance.AddBonuses(addBonusesAmount);

        Assert.Equal(expectedFunds, balance.Funds);
        Assert.Equal(expectedBonuses, balance.Bonuses);
        Assert.Equal(expectedCurrentOverdraft, balance.CurrentOverdraft);
        Assert.Equal(expectedMaxOverdraft, balance.MaxOverdraft);
    }

    [Theory]
    [MemberData(nameof(CannotAddNegativeFundsData))]
    public void Cannot_add_negative_funds(decimal initialBonuses, decimal maxOverdraft, decimal negativeAmount)
    {
        AccountBalance balance = new(bonuses: initialBonuses, maxOverdraft: maxOverdraft);
        Assert.Throws<ArgumentOutOfRangeException>(() => balance.AddFunds(negativeAmount));
    }

    [Theory]
    [MemberData(nameof(CannotAddNegativeBonusesData))]
    public void Cannot_add_negative_bonuses(decimal initialBonuses, decimal maxOverdraft, decimal negativeAmount)
    {
        AccountBalance balance = new(bonuses: initialBonuses, maxOverdraft: maxOverdraft);
        Assert.Throws<ArgumentOutOfRangeException>(() => balance.AddBonuses(negativeAmount));
    }

    [Theory]
    [MemberData(nameof(CannotWithdrawNegativeAmountData))]
    public void Cannot_withdraw_negative_amount(decimal initialBonuses, decimal maxOverdraft, decimal negativeAmount)
    {
        AccountBalance balance = new(bonuses: initialBonuses, maxOverdraft: maxOverdraft);
        Assert.Throws<ArgumentOutOfRangeException>(() => balance.Withdraw(negativeAmount));
    }
}