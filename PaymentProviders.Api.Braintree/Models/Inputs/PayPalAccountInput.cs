using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalAccountInput</c> input.</summary>
public class PayPalAccountInput
{
	[JsonProperty("payerId")]
	public string? PayerId { get; set; }
}
