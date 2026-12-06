using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>AuthenticationInsight</c> type.</summary>
public class AuthenticationInsight
{
	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("customerAuthenticationRegulationEnvironment")]
	public string? CustomerAuthenticationRegulationEnvironment { get; set; }

	[JsonProperty("customerAuthenticationIndicator")]
	public string? CustomerAuthenticationIndicator { get; set; }
}
