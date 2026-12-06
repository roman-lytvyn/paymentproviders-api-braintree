using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeApplePayCardInput</c> input.</summary>
public class TokenizeApplePayCardInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("applePaymentToken")]
	public ApplePaymentTokenInput? ApplePaymentToken { get; set; }
}
