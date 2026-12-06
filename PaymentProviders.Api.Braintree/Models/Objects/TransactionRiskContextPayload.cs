using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionRiskContextPayload</c> type.</summary>
public class TransactionRiskContextPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paypalRiskCorrelationId")]
	public string? PaypalRiskCorrelationId { get; set; }
}
