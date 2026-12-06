using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateDisputeTextEvidencePayload</c> type.</summary>
public class CreateDisputeTextEvidencePayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("evidence")]
	public DisputeTextEvidence? Evidence { get; set; }
}
