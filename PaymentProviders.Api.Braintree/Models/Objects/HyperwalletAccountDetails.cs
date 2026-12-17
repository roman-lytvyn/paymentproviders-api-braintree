using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>HyperwalletAccountDetails</c> type.</summary>
public class HyperwalletAccountDetails
{
	[JsonProperty("userId")]
	public string? UserId { get; set; }
}
