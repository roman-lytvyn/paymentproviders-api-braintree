using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisputeStatusEvent</c> type.</summary>
public class DisputeStatusEvent
{
	[JsonProperty("disbursementDate")]
	public string? DisbursementDate { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("timestamp")]
	public string? Timestamp { get; set; }

	[JsonProperty("effectiveDate")]
	public string? EffectiveDate { get; set; }
}
