using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RequestChargeFromInStoreReaderInput</c> input.</summary>
public class RequestChargeFromInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("readerId")]
	public string? ReaderId { get; set; }

	[JsonProperty("transaction")]
	public InStoreTransactionInput? Transaction { get; set; }
}
