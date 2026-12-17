using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizePayPalOneTimePaymentInput</c> input.</summary>
public class TokenizePayPalOneTimePaymentInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("paypalOneTimePayment")]
	public PayPalOneTimePaymentInput? PaypalOneTimePayment { get; set; }
}
