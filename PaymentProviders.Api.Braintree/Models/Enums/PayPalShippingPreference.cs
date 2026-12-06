namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>PayPalShippingPreference</c> enum.</summary>
public static class PayPalShippingPreference
{
	public const string BuyerSelectsAddress = "BUYER_SELECTS_ADDRESS";

	public const string MerchantProvidedAddressLocked = "MERCHANT_PROVIDED_ADDRESS_LOCKED";

	public const string NoShippingAddress = "NO_SHIPPING_ADDRESS";
}
