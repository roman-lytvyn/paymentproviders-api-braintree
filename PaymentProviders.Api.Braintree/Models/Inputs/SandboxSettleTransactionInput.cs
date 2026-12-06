using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SandboxSettleTransactionInput</c> input.</summary>
public class SandboxSettleTransactionInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("transactionId")]
	public string? TransactionId { get; set; }

	[JsonProperty("settlementState")]
	public string? SettlementState { get; set; }
}
