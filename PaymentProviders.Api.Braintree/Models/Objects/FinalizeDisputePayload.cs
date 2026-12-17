using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>FinalizeDisputePayload</c> type.</summary>
public class FinalizeDisputePayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("dispute")]
	public Dispute? Dispute { get; set; }
}
