using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalOrderDetailsPayload</c> type.</summary>
public class PayPalOrderDetailsPayload
{
	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("payerId")]
	public string? PayerId { get; set; }

	[JsonProperty("experienceStatus")]
	public string? ExperienceStatus { get; set; }
}
