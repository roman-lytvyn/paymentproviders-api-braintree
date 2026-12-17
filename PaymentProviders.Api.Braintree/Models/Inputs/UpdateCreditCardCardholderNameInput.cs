using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateCreditCardCardholderNameInput</c> input.</summary>
public class UpdateCreditCardCardholderNameInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("cardholderName")]
	public string? CardholderName { get; set; }

	[JsonProperty("verification")]
	public CreditCardVerificationOptionsInput? Verification { get; set; }
}
