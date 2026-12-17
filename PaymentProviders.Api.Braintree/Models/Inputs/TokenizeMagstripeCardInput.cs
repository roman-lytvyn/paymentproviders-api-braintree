using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeMagstripeCardInput</c> input.</summary>
public class TokenizeMagstripeCardInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("magstripeCard")]
	public MagstripeCardInput? MagstripeCard { get; set; }

	[JsonProperty("paymentReaderMetadata")]
	public PaymentReaderMetadataInput? PaymentReaderMetadata { get; set; }
}
