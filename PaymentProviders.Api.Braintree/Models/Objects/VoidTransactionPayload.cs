using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VoidTransactionPayload</c> type.</summary>
public class VoidTransactionPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("transaction")]
	public Transaction? Transaction { get; set; }
}
