using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MerchantAccount</c> type.</summary>
public class MerchantAccount
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("currencyCode")]
	public string? CurrencyCode { get; set; }

	[JsonProperty("dbaName")]
	public string? DbaName { get; set; }

	[JsonProperty("externalId")]
	public string? ExternalId { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("isDefault")]
	public bool? IsDefault { get; set; }

	[JsonProperty("paypalAccount")]
	public PayPalAccountDetails? PaypalAccount { get; set; }

	[JsonProperty("hyperwalletAccount")]
	public HyperwalletAccountDetails? HyperwalletAccount { get; set; }

	[JsonProperty("venmoAccount")]
	public VenmoAccountDetails? VenmoAccount { get; set; }

	[JsonProperty("threeDSecure")]
	public MerchantAccountThreeDSecureConfiguration? ThreeDSecure { get; set; }

	[JsonProperty("capabilities")]
	public MerchantAccountCapabilities? Capabilities { get; set; }

	[JsonProperty("accountType")]
	public string? AccountType { get; set; }
}
