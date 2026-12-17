using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PartialCaptureTransactionPayload</c> type.</summary>
public class PartialCaptureTransactionPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("capture")]
	public Transaction? Capture { get; set; }
}
