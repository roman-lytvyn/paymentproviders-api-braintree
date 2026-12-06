using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateInStoreLocationPayload</c> type.</summary>
public class CreateInStoreLocationPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("location")]
	public InStoreLocation? Location { get; set; }
}
