using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteDisputeEvidencePayload</c> type.</summary>
public class DeleteDisputeEvidencePayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
