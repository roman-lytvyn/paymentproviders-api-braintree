using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoPayerInfo</c> type.</summary>
public class VenmoPayerInfo
{
	[JsonProperty("firstName")]
	public string? FirstName { get; set; }

	[JsonProperty("lastName")]
	public string? LastName { get; set; }

	[JsonProperty("phoneNumber")]
	public string? PhoneNumber { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("externalId")]
	public string? ExternalId { get; set; }

	[JsonProperty("userName")]
	public string? UserName { get; set; }

	[JsonProperty("billingAddress")]
	public Address? BillingAddress { get; set; }

	[JsonProperty("shippingAddress")]
	public Address? ShippingAddress { get; set; }
}
