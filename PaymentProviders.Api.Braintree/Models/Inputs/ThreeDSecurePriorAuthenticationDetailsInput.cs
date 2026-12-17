using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecurePriorAuthenticationDetailsInput</c> input.</summary>
public class ThreeDSecurePriorAuthenticationDetailsInput
{
	[JsonProperty("dsTransactionId")]
	public string? DsTransactionId { get; set; }

	[JsonProperty("acsTransactionId")]
	public string? AcsTransactionId { get; set; }

	[JsonProperty("authenticationMethod")]
	public string? AuthenticationMethod { get; set; }

	[JsonProperty("authenticationTime")]
	public string? AuthenticationTime { get; set; }
}
