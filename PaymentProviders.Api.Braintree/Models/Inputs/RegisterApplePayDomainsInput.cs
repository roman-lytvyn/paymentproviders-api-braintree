using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RegisterApplePayDomainsInput</c> input.</summary>
public class RegisterApplePayDomainsInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("domains")]
	public List<string>? Domains { get; set; }
}
