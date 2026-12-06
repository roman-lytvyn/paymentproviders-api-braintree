using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateCustomerPayload</c> type.</summary>
public class UpdateCustomerPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("customer")]
	public Customer? Customer { get; set; }
}
