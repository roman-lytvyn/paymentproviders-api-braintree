using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecurePriorAuthenticationInput</c> input.</summary>
public class ThreeDSecurePriorAuthenticationInput
{
	[JsonProperty("authenticationId")]
	public string? AuthenticationId { get; set; }

	[JsonProperty("authenticationDetails")]
	public ThreeDSecurePriorAuthenticationDetailsInput? AuthenticationDetails { get; set; }
}
