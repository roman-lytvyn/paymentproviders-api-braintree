using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreditCardInput</c> input.</summary>
public class CreditCardInput
{
	[JsonProperty("number")]
	public string? Number { get; set; }

	[JsonProperty("expirationYear")]
	public string? ExpirationYear { get; set; }

	[JsonProperty("expirationMonth")]
	public string? ExpirationMonth { get; set; }

	[JsonProperty("cvv")]
	public string? Cvv { get; set; }

	[JsonProperty("cardholderName")]
	public string? CardholderName { get; set; }

	[JsonProperty("billingAddress")]
	public AddressInput? BillingAddress { get; set; }
}
