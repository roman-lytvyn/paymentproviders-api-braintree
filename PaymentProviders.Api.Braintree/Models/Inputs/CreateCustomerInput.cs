using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateCustomerInput</c> input.</summary>
public class CreateCustomerInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("customer")]
	public CustomerInput? Customer { get; set; }
}
