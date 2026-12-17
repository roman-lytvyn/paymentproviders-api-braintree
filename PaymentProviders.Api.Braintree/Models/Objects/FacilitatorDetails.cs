using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>FacilitatorDetails</c> type.</summary>
public class FacilitatorDetails
{
	[JsonProperty("oauthApplication")]
	public OAuthApplication? OauthApplication { get; set; }
}
