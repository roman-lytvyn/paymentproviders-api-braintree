using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateTransactionRiskContextInput</c> input.</summary>
public class CreateTransactionRiskContextInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paypalRiskCorrelationId")]
	public string? PaypalRiskCorrelationId { get; set; }

	[JsonProperty("riskContext")]
	public PayPalTransactionRiskContextInput? RiskContext { get; set; }
}
