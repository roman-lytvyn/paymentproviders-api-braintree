using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RequestRefundFromInStoreReaderInput</c> input.</summary>
public class RequestRefundFromInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("readerId")]
	public string? ReaderId { get; set; }

	[JsonProperty("refund")]
	public InStoreRefundInput? Refund { get; set; }
}
