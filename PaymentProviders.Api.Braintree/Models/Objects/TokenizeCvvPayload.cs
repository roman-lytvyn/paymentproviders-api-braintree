using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeCvvPayload</c> type.</summary>
public class TokenizeCvvPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("tokenizedCvv")]
	public TokenizedCvv? TokenizedCvv { get; set; }
}
