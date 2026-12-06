using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>Verification</c> type.</summary>
public class Verification
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("paymentMethodSnapshot")]
	public PaymentMethodSnapshot? PaymentMethodSnapshot { get; set; }

	[JsonProperty("paymentMethod")]
	public PaymentMethod? PaymentMethod { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("processorResponse")]
	public VerificationProcessorResponse? ProcessorResponse { get; set; }

	[JsonProperty("networkResponse")]
	public PaymentNetworkResponse? NetworkResponse { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("gatewayRejectionReason")]
	public string? GatewayRejectionReason { get; set; }

	[JsonProperty("riskData")]
	public RiskData? RiskData { get; set; }

	[JsonProperty("paymentMethodVerificationDetails")]
	public VerificationDetails? PaymentMethodVerificationDetails { get; set; }
}
