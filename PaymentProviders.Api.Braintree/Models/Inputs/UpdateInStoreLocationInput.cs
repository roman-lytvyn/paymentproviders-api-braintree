using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateInStoreLocationInput</c> input.</summary>
public class UpdateInStoreLocationInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("locationId")]
	public string? LocationId { get; set; }

	[JsonProperty("location")]
	public InStoreLocationUpdateInput? Location { get; set; }
}
