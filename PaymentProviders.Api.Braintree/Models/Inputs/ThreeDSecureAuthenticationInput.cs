using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecureAuthenticationInput</c> input.</summary>
public class ThreeDSecureAuthenticationInput
{
	[JsonProperty("authenticationId")]
	public string? AuthenticationId { get; set; }

	[JsonProperty("passThrough")]
	public ThreeDSecurePassThroughInput? PassThrough { get; set; }

	[JsonProperty("required")]
	public bool? Required { get; set; }
}
