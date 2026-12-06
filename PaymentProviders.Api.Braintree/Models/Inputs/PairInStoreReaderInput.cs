using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PairInStoreReaderInput</c> input.</summary>
public class PairInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("userCode")]
	public string? UserCode { get; set; }

	[JsonProperty("reader")]
	public InStoreReaderSetupInput? Reader { get; set; }
}
