using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateDisputeTextEvidenceInput</c> input.</summary>
public class CreateDisputeTextEvidenceInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("disputeId")]
	public string? DisputeId { get; set; }

	[JsonProperty("category")]
	public string? Category { get; set; }

	[JsonProperty("content")]
	public string? Content { get; set; }
}
