using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>FinalizeDisputeInput</c> input.</summary>
public class FinalizeDisputeInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("disputeId")]
	public string? DisputeId { get; set; }
}
