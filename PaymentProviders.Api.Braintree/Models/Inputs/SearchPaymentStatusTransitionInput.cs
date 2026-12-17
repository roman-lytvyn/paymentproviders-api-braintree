using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentStatusTransitionInput</c> input.</summary>
public class SearchPaymentStatusTransitionInput
{
	[JsonProperty("failedAt")]
	public SearchTimestampInput? FailedAt { get; set; }

	[JsonProperty("settledAt")]
	public SearchTimestampInput? SettledAt { get; set; }

	[JsonProperty("submittedForSettlementAt")]
	public SearchTimestampInput? SubmittedForSettlementAt { get; set; }

	[JsonProperty("voidedAt")]
	public SearchTimestampInput? VoidedAt { get; set; }

	[JsonProperty("authorizationExpiredAt")]
	public SearchTimestampInput? AuthorizationExpiredAt { get; set; }

	[JsonProperty("authorizedAt")]
	public SearchTimestampInput? AuthorizedAt { get; set; }

	[JsonProperty("gatewayRejectedAt")]
	public SearchTimestampInput? GatewayRejectedAt { get; set; }

	[JsonProperty("processorDeclinedAt")]
	public SearchTimestampInput? ProcessorDeclinedAt { get; set; }
}
