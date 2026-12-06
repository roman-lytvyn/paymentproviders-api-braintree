using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalOrderDetailsInput</c> input.</summary>
public class PayPalOrderDetailsInput
{
	[JsonProperty("orderId")]
	public string? OrderId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }
}
