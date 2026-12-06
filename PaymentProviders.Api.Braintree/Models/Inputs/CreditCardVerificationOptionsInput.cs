using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreditCardVerificationOptionsInput</c> input.</summary>
public class CreditCardVerificationOptionsInput
{
	[JsonProperty("accountType")]
	public string? AccountType { get; set; }

	[JsonProperty("riskData")]
	public RiskDataInput? RiskData { get; set; }

	[JsonProperty("fraudTools")]
	public CreditCardFraudToolsOptionsInput? FraudTools { get; set; }

	[JsonProperty("tokenizedCvv")]
	public string? TokenizedCvv { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("skip")]
	public bool? Skip { get; set; }
}
