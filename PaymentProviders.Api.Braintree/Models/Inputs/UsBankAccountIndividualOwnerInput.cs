using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UsBankAccountIndividualOwnerInput</c> input.</summary>
public class UsBankAccountIndividualOwnerInput
{
	[JsonProperty("firstName")]
	public string? FirstName { get; set; }

	[JsonProperty("lastName")]
	public string? LastName { get; set; }
}
