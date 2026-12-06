using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UnregisterApplePayDomainInput</c> input.</summary>
public class UnregisterApplePayDomainInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("domain")]
	public string? Domain { get; set; }
}
