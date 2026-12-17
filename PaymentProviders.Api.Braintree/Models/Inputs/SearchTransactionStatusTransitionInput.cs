using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchTransactionStatusTransitionInput</c> input.</summary>
public class SearchTransactionStatusTransitionInput
{
	[JsonProperty("failedAt")]
	public SearchTimestampInput? FailedAt { get; set; }

	[JsonProperty("settledAt")]
	public SearchTimestampInput? SettledAt { get; set; }

	[JsonProperty("submittedForSettlementAt")]
	public SearchTimestampInput? SubmittedForSettlementAt { get; set; }

	[JsonProperty("voidedAt")]
	public SearchTimestampInput? VoidedAt { get; set; }
}
