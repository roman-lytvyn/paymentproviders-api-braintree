using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateCustomerPayload</c> type.</summary>
public class CreateCustomerPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("customer")]
	public Customer? Customer { get; set; }
}
