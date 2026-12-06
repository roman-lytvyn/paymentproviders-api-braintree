using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeCvvInput</c> input.</summary>
public class TokenizeCvvInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("cvv")]
	public string? Cvv { get; set; }
}
