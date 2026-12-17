using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>OpenBankingConfiguration</c> type.</summary>
public class OpenBankingConfiguration
{
	[JsonProperty("businessNames")]
	public List<string>? BusinessNames { get; set; }

	[JsonProperty("allowListedDomains")]
	public List<string>? AllowListedDomains { get; set; }

	[JsonProperty("profileId")]
	public string? ProfileId { get; set; }
}
