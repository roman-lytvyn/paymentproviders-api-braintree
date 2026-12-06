using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeCreditCardOptionsInput</c> input.</summary>
public class TokenizeCreditCardOptionsInput
{
	[JsonProperty("validate")]
	public bool? Validate { get; set; }
}
