using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentMethod</c> type.</summary>
public class PaymentMethod
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("usage")]
	public string? Usage { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("details")]
	public PaymentMethodDetails? Details { get; set; }

	[JsonProperty("verifications")]
	public VerificationConnection? Verifications { get; set; }

	[JsonProperty("customer")]
	public Customer? Customer { get; set; }
}
