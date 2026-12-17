using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreditCardDetails</c> type.</summary>
public class CreditCardDetails
{
	[JsonProperty("brandCode")]
	public string? BrandCode { get; set; }

	[JsonProperty("last4")]
	public string? Last4 { get; set; }

	[JsonProperty("bin")]
	public string? Bin { get; set; }

	[JsonProperty("binData")]
	public BinRecord? BinData { get; set; }

	[JsonProperty("expirationMonth")]
	public string? ExpirationMonth { get; set; }

	[JsonProperty("expirationYear")]
	public string? ExpirationYear { get; set; }

	[JsonProperty("cardholderName")]
	public string? CardholderName { get; set; }

	[JsonProperty("uniqueNumberIdentifier")]
	public string? UniqueNumberIdentifier { get; set; }

	[JsonProperty("origin")]
	public PaymentMethodOrigin? Origin { get; set; }

	[JsonProperty("billingAddress")]
	public Address? BillingAddress { get; set; }

	[JsonProperty("threeDSecure")]
	public ThreeDSecureDetails? ThreeDSecure { get; set; }

	[JsonProperty("cardOnFileNetworkTokenized")]
	public bool? CardOnFileNetworkTokenized { get; set; }

	[JsonProperty("paymentAccountReference")]
	public string? PaymentAccountReference { get; set; }
}
