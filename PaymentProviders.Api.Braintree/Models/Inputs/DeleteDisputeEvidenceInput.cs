using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteDisputeEvidenceInput</c> input.</summary>
public class DeleteDisputeEvidenceInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("evidenceId")]
	public string? EvidenceId { get; set; }

	[JsonProperty("disputeId")]
	public string? DisputeId { get; set; }
}
