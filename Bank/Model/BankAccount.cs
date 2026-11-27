namespace Bank.Model
{
    public sealed class BankAccount
    {
        public Guid Id { get; private set; }

        public decimal Balance { get; set; }

        public TypeBankAccount TypeBankAccount { get; set; }

        public BankAccount() => Id = Guid.NewGuid();

        public BankAccount(decimal balance, TypeBankAccount typeBankAccount)
        {
            Id = Guid.NewGuid();
            Balance = balance;
            TypeBankAccount = typeBankAccount;
        }

        public bool TakeMoney(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            if (amount > Balance)
                throw new ArgumentOutOfRangeException(nameof(amount));

            Balance -= amount;

            return true;
        }

        public bool PutMoney(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            Balance += amount;

            return true;
        }

        public bool Transfer(BankAccount toBankAccount, decimal amount)
        {
            if (!TakeMoney(amount) ||
                !toBankAccount.PutMoney(amount))
            {
                return false;
            }

            return true;
        }
    }
}
