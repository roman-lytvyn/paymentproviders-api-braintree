using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionPackageTracker</c> type.</summary>
public class TransactionPackageTracker
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("trackingNumber")]
	public string? TrackingNumber { get; set; }

	[JsonProperty("carrier")]
	public string? Carrier { get; set; }

	[JsonProperty("paypalTrackerId")]
	public string? PaypalTrackerId { get; set; }
}
