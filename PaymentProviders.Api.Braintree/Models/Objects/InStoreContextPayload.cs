using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreContextPayload</c> type.</summary>
public class InStoreContextPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("reader")]
	public InStoreReader? Reader { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }
}
