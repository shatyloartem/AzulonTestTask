using Wallet.Enums;

namespace Wallet.Interfaces
{
    public interface IWalletController
    {
        public int GetAmount(CurrencyType currency);
        public void Spend(CurrencyType currency, int amount);
        public string GetCurrencySymbol(CurrencyType currency);
    }
}