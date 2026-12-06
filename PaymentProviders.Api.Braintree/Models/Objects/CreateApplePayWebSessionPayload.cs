using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateApplePayWebSessionPayload</c> type.</summary>
public class CreateApplePayWebSessionPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("merchantSessionIdentifier")]
	public string? MerchantSessionIdentifier { get; set; }
}
