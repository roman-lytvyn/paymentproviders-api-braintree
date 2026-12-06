using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecureDetails</c> type.</summary>
public class ThreeDSecureDetails
{
	[JsonProperty("authentication")]
	public ThreeDSecureAuthentication? Authentication { get; set; }

	[JsonProperty("authenticationInsight")]
	public AuthenticationInsight? AuthenticationInsight { get; set; }
}
