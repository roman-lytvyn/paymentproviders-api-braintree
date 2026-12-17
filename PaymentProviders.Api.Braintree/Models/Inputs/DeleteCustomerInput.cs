using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteCustomerInput</c> input.</summary>
public class DeleteCustomerInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }
}
