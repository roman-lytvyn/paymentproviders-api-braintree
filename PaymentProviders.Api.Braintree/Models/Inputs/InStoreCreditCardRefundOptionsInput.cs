using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreCreditCardRefundOptionsInput</c> input.</summary>
public class InStoreCreditCardRefundOptionsInput
{
	[JsonProperty("paymentInitiatedAt")]
	public string? PaymentInitiatedAt { get; set; }

	[JsonProperty("merchantCategoryCode")]
	public string? MerchantCategoryCode { get; set; }
}
