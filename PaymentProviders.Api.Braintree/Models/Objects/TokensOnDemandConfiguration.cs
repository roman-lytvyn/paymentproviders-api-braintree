using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokensOnDemandConfiguration</c> type.</summary>
public class TokensOnDemandConfiguration
{
	[JsonProperty("enabled")]
	public bool? Enabled { get; set; }

	[JsonProperty("tokenExchange")]
	public TokenExchangeConfiguration? TokenExchange { get; set; }
}
