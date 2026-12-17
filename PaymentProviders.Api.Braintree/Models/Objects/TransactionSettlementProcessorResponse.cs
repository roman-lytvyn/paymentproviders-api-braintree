using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionSettlementProcessorResponse</c> type.</summary>
public class TransactionSettlementProcessorResponse
{
	[JsonProperty("legacyCode")]
	public string? LegacyCode { get; set; }

	[JsonProperty("message")]
	public string? Message { get; set; }

	[JsonProperty("achReturnCode")]
	public string? AchReturnCode { get; set; }

	[JsonProperty("achRejectReason")]
	public string? AchRejectReason { get; set; }
}
