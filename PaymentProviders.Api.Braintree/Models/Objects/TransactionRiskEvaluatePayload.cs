using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionRiskEvaluatePayload</c> type.</summary>
public class TransactionRiskEvaluatePayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("riskData")]
	public RiskData? RiskData { get; set; }
}
