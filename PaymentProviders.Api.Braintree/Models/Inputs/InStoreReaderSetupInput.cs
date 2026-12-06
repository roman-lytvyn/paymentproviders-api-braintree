using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreReaderSetupInput</c> input.</summary>
public class InStoreReaderSetupInput
{
	[JsonProperty("locationId")]
	public string? LocationId { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }
}
