using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VerifyCreditCardInput</c> input.</summary>
public class VerifyCreditCardInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("options")]
	public CreditCardVerificationOptionsInput? Options { get; set; }
}
