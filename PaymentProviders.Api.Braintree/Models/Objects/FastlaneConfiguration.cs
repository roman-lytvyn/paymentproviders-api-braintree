using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>FastlaneConfiguration</c> type.</summary>
public class FastlaneConfiguration
{
	[JsonProperty("enabled")]
	public bool? Enabled { get; set; }

	[JsonProperty("tokensOnDemand")]
	public TokensOnDemandConfiguration? TokensOnDemand { get; set; }
}
