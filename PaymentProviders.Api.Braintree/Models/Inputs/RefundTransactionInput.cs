using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RefundTransactionInput</c> input.</summary>
public class RefundTransactionInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("apiRequestKey")]
	public string? ApiRequestKey { get; set; }

	[JsonProperty("transactionId")]
	public string? TransactionId { get; set; }

	[JsonProperty("refund")]
	public RefundInput? Refund { get; set; }
}
