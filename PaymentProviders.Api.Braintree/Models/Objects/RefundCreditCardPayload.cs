using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RefundCreditCardPayload</c> type.</summary>
public class RefundCreditCardPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("refund")]
	public Refund? Refund { get; set; }
}
