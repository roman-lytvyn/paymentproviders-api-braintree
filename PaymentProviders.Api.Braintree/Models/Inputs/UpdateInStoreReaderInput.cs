using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateInStoreReaderInput</c> input.</summary>
public class UpdateInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("readerId")]
	public string? ReaderId { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("locationId")]
	public string? LocationId { get; set; }
}
