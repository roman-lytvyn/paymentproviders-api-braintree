using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentMethodOrigin</c> type.</summary>
public class PaymentMethodOrigin
{
	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("details")]
	public PaymentMethodOriginDetails? Details { get; set; }
}
