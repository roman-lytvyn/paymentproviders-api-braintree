using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RefundTransactionPayload</c> type.</summary>
public class RefundTransactionPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("refund")]
	public Refund? Refund { get; set; }
}
