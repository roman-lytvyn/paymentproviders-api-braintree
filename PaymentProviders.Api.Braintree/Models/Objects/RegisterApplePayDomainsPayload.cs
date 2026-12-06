using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RegisterApplePayDomainsPayload</c> type.</summary>
public class RegisterApplePayDomainsPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
