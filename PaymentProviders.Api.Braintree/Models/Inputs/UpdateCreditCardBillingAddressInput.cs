using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateCreditCardBillingAddressInput</c> input.</summary>
public class UpdateCreditCardBillingAddressInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("billingAddress")]
	public AddressInput? BillingAddress { get; set; }

	[JsonProperty("verification")]
	public CreditCardVerificationOptionsInput? Verification { get; set; }
}
