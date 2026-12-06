using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateDisputeFileEvidenceInput</c> input.</summary>
public class CreateDisputeFileEvidenceInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("disputeId")]
	public string? DisputeId { get; set; }

	[JsonProperty("category")]
	public string? Category { get; set; }
}
