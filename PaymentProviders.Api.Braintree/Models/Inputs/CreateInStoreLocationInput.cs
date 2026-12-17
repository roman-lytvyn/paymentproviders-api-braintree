using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateInStoreLocationInput</c> input.</summary>
public class CreateInStoreLocationInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("location")]
	public InStoreLocationInput? Location { get; set; }
}
