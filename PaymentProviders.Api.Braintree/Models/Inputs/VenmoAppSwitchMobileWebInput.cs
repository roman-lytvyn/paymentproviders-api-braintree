using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoAppSwitchMobileWebInput</c> input.</summary>
public class VenmoAppSwitchMobileWebInput
{
	[JsonProperty("buyerUserAgent")]
	public string? BuyerUserAgent { get; set; }

	[JsonProperty("isIncognito")]
	public bool? IsIncognito { get; set; }
}
