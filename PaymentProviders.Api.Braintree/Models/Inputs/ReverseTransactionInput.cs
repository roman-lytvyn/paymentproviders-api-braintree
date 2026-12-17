using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ReverseTransactionInput</c> input.</summary>
public class ReverseTransactionInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("apiRequestKey")]
	public string? ApiRequestKey { get; set; }

	[JsonProperty("transactionId")]
	public string? TransactionId { get; set; }
}
