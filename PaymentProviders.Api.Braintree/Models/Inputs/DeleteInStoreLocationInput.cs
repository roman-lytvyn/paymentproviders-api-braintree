using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteInStoreLocationInput</c> input.</summary>
public class DeleteInStoreLocationInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("locationId")]
	public string? LocationId { get; set; }
}
