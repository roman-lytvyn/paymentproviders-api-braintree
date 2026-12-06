using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RequestVaultFromInStoreReaderInput</c> input.</summary>
public class RequestVaultFromInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("readerId")]
	public string? ReaderId { get; set; }

	[JsonProperty("verification")]
	public PaymentMethodVerificationOptionsInput? Verification { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }
}
