using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreditCardFraudToolsOptionsInput</c> input.</summary>
public class CreditCardFraudToolsOptionsInput
{
	[JsonProperty("skipCvv")]
	public bool? SkipCvv { get; set; }

	[JsonProperty("skipAvs")]
	public bool? SkipAvs { get; set; }

	[JsonProperty("skipAdvancedFraudChecking")]
	public bool? SkipAdvancedFraudChecking { get; set; }
}
