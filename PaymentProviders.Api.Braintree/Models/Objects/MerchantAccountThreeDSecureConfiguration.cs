using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MerchantAccountThreeDSecureConfiguration</c> type.</summary>
public class MerchantAccountThreeDSecureConfiguration
{
	[JsonProperty("v1")]
	public MerchantAccountThreeDSecureVersionConfiguration? V1 { get; set; }

	[JsonProperty("v2")]
	public MerchantAccountThreeDSecureVersionConfiguration? V2 { get; set; }
}
