using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CaptureTransactionInput</c> input.</summary>
public class CaptureTransactionInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("apiRequestKey")]
	public string? ApiRequestKey { get; set; }

	[JsonProperty("transactionId")]
	public string? TransactionId { get; set; }

	[JsonProperty("transaction")]
	public CaptureTransactionOptionsInput? Transaction { get; set; }
}
