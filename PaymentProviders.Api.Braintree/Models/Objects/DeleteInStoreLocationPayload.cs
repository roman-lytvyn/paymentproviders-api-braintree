using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteInStoreLocationPayload</c> type.</summary>
public class DeleteInStoreLocationPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
