using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentLevelFeeReport</c> type.</summary>
public class PaymentLevelFeeReport
{
	[JsonProperty("url")]
	public string? Url { get; set; }
}
