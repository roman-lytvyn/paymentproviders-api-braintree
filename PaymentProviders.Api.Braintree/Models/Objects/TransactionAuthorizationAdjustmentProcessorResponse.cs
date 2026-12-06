using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionAuthorizationAdjustmentProcessorResponse</c> type.</summary>
public class TransactionAuthorizationAdjustmentProcessorResponse
{
	[JsonProperty("legacyCode")]
	public string? LegacyCode { get; set; }

	[JsonProperty("message")]
	public string? Message { get; set; }

	[JsonProperty("declineType")]
	public string? DeclineType { get; set; }
}
