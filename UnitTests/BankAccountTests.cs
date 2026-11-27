namespace UnitTests
{
    public sealed class BankAccountTests
    {
        [Fact]
        public void TakeMoney_ValidAmount_DecreasesBalance()
        {
            // Arrange (Подготовка)
            var account = new BankAccount(100m, TypeBankAccount.Current);

            // Act (Действие)
            var result = account.TakeMoney(40m);

            // Assert (Проверка)
            Assert.True(result);
            Assert.Equal(60m, account.Balance);
        }

        [Fact]
        public void TakeMoney_NegativeAmount_ThrowsException()
        {
            // Arrange
            var account = new BankAccount(100m, TypeBankAccount.Current);

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => account.TakeMoney(-10m));
        }

        [Fact]
        public void TakeMoney_MoreThanBalance_ThrowsException()
        {
            // Arrange
            var account = new BankAccount(50m, TypeBankAccount.Current);

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => account.TakeMoney(100m));
        }
    }
}
