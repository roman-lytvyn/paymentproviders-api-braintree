using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalOneTimePaymentInput</c> input.</summary>
public class PayPalOneTimePaymentInput
{
	[JsonProperty("payerId")]
	public string? PayerId { get; set; }

	[JsonProperty("paymentId")]
	public string? PaymentId { get; set; }
}
