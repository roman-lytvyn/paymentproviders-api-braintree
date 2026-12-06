using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PartialCaptureTransactionInput</c> input.</summary>
public class PartialCaptureTransactionInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("apiRequestKey")]
	public string? ApiRequestKey { get; set; }

	[JsonProperty("transactionId")]
	public string? TransactionId { get; set; }

	[JsonProperty("transaction")]
	public PartialCaptureTransactionOptionsInput? Transaction { get; set; }
}
