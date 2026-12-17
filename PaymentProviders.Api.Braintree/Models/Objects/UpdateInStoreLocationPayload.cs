using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateInStoreLocationPayload</c> type.</summary>
public class UpdateInStoreLocationPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("location")]
	public InStoreLocation? Location { get; set; }
}
