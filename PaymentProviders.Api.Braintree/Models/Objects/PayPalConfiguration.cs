using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalConfiguration</c> type.</summary>
public class PayPalConfiguration
{
	[JsonProperty("displayName")]
	public string? DisplayName { get; set; }

	[JsonProperty("clientId")]
	public string? ClientId { get; set; }

	[JsonProperty("assetsUrl")]
	public string? AssetsUrl { get; set; }

	[JsonProperty("environment")]
	public string? Environment { get; set; }

	[JsonProperty("unvettedMerchant")]
	public bool? UnvettedMerchant { get; set; }

	[JsonProperty("braintreeClientId")]
	public string? BraintreeClientId { get; set; }

	[JsonProperty("billingAgreementsEnabled")]
	public bool? BillingAgreementsEnabled { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("currencyCode")]
	public string? CurrencyCode { get; set; }

	[JsonProperty("payeeEmail")]
	public string? PayeeEmail { get; set; }
}
