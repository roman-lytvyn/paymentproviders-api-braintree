using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenExchangeConfiguration</c> type.</summary>
public class TokenExchangeConfiguration
{
	[JsonProperty("enabled")]
	public bool? Enabled { get; set; }
}
