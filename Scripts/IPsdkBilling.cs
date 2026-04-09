// ============================================================
//  IPsdkBilling.cs
//  Part of: 1010! Block Puzzle Game
//
//  ⚠️  DEMO STUB — Full source code available for purchase.
//  📩  Contact: contact@yourdomain.com
//  🌐  More games: https://yourdomain.com
// ============================================================


// SourcesPostProcessor 
using System;

namespace TabTale.Plugins.PSDK
{
	public interface IPsdkBilling : IPsdkService
	{
		bool IsInitialised();

		bool IsPurchaseInProgress();

		bool IsRestoreInProgress();

		void InitBilling();

		void RestorePurchases();

		void PurchaseItem(string itemId);

		bool IsPurchased(string itemId);

		bool IsConsumable(string itemId);

		string GetLocalizedPriceString(string itemId);

		string GetISOCurrencySymbol(string itemId);

		decimal GetPriceInLocalCurrency(string itemId);

		void ClearTransactions();

		bool IsNoAdsItem(string iapId);

		string GetMainId(string iapId);

		SubscriptionItemInfo GetSubscriptionInfo(string itemId);
	}
}