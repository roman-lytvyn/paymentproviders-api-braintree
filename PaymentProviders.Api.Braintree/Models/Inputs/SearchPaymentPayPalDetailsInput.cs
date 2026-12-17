using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentPayPalDetailsInput</c> input.</summary>
public class SearchPaymentPayPalDetailsInput
{
	[JsonProperty("payerEmail")]
	public SearchTextInput? PayerEmail { get; set; }

	[JsonProperty("authorizationId")]
	public SearchTextInput? AuthorizationId { get; set; }

	[JsonProperty("paymentId")]
	public SearchTextInput? PaymentId { get; set; }
}
