using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UnregisterApplePayDomainPayload</c> type.</summary>
public class UnregisterApplePayDomainPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
