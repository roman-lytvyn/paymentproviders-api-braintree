using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VaultCreditCardVerificationOptionsInput</c> input.</summary>
public class VaultCreditCardVerificationOptionsInput
{
	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("skip")]
	public bool? Skip { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("fraudTools")]
	public CreditCardFraudToolsOptionsInput? FraudTools { get; set; }
}
