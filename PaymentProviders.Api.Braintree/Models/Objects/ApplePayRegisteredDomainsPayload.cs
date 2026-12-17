using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ApplePayRegisteredDomainsPayload</c> type.</summary>
public class ApplePayRegisteredDomainsPayload
{
	[JsonProperty("registeredDomains")]
	public List<string>? RegisteredDomains { get; set; }
}
