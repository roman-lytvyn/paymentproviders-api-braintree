using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ReverseTransactionPayload</c> type.</summary>
public class ReverseTransactionPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("reversal")]
	public TransactionReversal? Reversal { get; set; }
}
