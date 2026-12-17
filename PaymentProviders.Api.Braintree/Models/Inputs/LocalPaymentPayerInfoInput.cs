using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>LocalPaymentPayerInfoInput</c> input.</summary>
public class LocalPaymentPayerInfoInput
{
	[JsonProperty("givenName")]
	public string? GivenName { get; set; }

	[JsonProperty("surname")]
	public string? Surname { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("phoneNumber")]
	public string? PhoneNumber { get; set; }

	[JsonProperty("phoneCountryCode")]
	public string? PhoneCountryCode { get; set; }

	[JsonProperty("shippingAddress")]
	public LocalPaymentAddressInput? ShippingAddress { get; set; }

	[JsonProperty("billingAddress")]
	public LocalPaymentAddressInput? BillingAddress { get; set; }
}
