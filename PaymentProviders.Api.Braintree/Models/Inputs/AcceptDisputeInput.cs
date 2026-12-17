using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>AcceptDisputeInput</c> input.</summary>
public class AcceptDisputeInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("disputeId")]
	public string? DisputeId { get; set; }
}
