using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateDisputeFileEvidencePayload</c> type.</summary>
public class CreateDisputeFileEvidencePayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("evidence")]
	public DisputeFileEvidence? Evidence { get; set; }

	[JsonProperty("dispute")]
	public Dispute? Dispute { get; set; }
}
