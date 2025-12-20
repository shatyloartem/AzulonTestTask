using System.Collections.Generic;
using UnityEngine;
using Wallet.Enums;
using Wallet.Interfaces;

namespace Wallet
{
    public class WalletController : MonoBehaviour, IWalletController
    {
        private readonly Dictionary<CurrencyType, int> _wallet = new();

        private readonly IReadOnlyDictionary<CurrencyType, string> _symbols = new Dictionary<CurrencyType, string>
        {
            { CurrencyType.Coins, "$" }
        };
        
        private void Start()
        {
            // TODO: Load from saves
            _wallet.Add(CurrencyType.Coins, 500);
        }

        public int GetAmount(CurrencyType currency) => _wallet.GetValueOrDefault(currency, 0);
        
        public void Spend(CurrencyType currency, int amount) => _wallet[currency] -= amount;
        
        public string GetCurrencySymbol(CurrencyType currency) => _symbols.GetValueOrDefault(currency, "");
    }
}