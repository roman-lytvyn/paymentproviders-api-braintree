using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ExternalPaymentResponseInput</c> input.</summary>
public class ExternalPaymentResponseInput
{
	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("reason")]
	public string? Reason { get; set; }
}
