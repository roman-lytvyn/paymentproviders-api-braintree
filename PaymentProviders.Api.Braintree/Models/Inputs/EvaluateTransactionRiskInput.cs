using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>EvaluateTransactionRiskInput</c> input.</summary>
public class EvaluateTransactionRiskInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("transaction")]
	public TransactionRiskEvaluateInput? Transaction { get; set; }
}
