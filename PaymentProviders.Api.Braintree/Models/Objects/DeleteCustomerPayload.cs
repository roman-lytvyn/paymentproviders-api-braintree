using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteCustomerPayload</c> type.</summary>
public class DeleteCustomerPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
