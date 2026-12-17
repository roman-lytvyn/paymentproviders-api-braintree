using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RefundUsBankAccountPayload</c> type.</summary>
public class RefundUsBankAccountPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("refund")]
	public Refund? Refund { get; set; }
}
