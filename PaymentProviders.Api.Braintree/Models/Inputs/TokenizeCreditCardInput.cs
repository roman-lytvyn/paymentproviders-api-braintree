using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeCreditCardInput</c> input.</summary>
public class TokenizeCreditCardInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("creditCard")]
	public CreditCardInput? CreditCard { get; set; }

	[JsonProperty("options")]
	public TokenizeCreditCardOptionsInput? Options { get; set; }
}
