using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>AcceptDisputePayload</c> type.</summary>
public class AcceptDisputePayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("dispute")]
	public Dispute? Dispute { get; set; }
}
