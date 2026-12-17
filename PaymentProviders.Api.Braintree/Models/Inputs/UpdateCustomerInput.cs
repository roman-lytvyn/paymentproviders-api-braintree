using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateCustomerInput</c> input.</summary>
public class UpdateCustomerInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }

	[JsonProperty("customer")]
	public CustomerInput? Customer { get; set; }
}
