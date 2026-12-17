using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentStatusEvent</c> interface: <see cref="TypeName"/> says which type came back.</summary>
public class PaymentStatusEvent
{
	/// <summary>Name of the type that came back.</summary>
	[JsonProperty("__typename")]
	public string? TypeName { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("timestamp")]
	public string? Timestamp { get; set; }

	[JsonProperty("amount")]
	public MonetaryAmount? Amount { get; set; }

	[JsonProperty("source")]
	public string? Source { get; set; }

	[JsonProperty("terminal")]
	public bool? Terminal { get; set; }

	[JsonProperty("processorResponse")]
	public PaymentStatusEventProcessorResponse? ProcessorResponse { get; set; }

	[JsonProperty("networkResponse")]
	public PaymentNetworkResponse? NetworkResponse { get; set; }

	[JsonProperty("riskDecision")]
	public string? RiskDecision { get; set; }

	[JsonProperty("authorizationExpiresAt")]
	public string? AuthorizationExpiresAt { get; set; }

	[JsonProperty("userName")]
	public string? UserName { get; set; }

	[JsonProperty("merchantAdviceCodeResponse")]
	public MerchantAdviceCodeResponse? MerchantAdviceCodeResponse { get; set; }

	[JsonProperty("gatewayRejectionReason")]
	public string? GatewayRejectionReason { get; set; }

	[JsonProperty("duplicateOf")]
	public Transaction? DuplicateOf { get; set; }

	[JsonProperty("declineType")]
	public string? DeclineType { get; set; }

	[JsonProperty("settlementBatchId")]
	public string? SettlementBatchId { get; set; }
}
