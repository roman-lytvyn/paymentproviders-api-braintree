using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeEmvCardInput</c> input.</summary>
public class TokenizeEmvCardInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("emvCard")]
	public EmvCardInput? EmvCard { get; set; }

	[JsonProperty("paymentReaderMetadata")]
	public PaymentReaderMetadataInput? PaymentReaderMetadata { get; set; }
}
