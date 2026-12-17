using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateOfflineDeclinedTransactionInput</c> input.</summary>
public class CreateOfflineDeclinedTransactionInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("transaction")]
	public TransactionInput? Transaction { get; set; }
}
