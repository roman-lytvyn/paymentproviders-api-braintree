using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoAppSwitchMobileWeb</c> type.</summary>
public class VenmoAppSwitchMobileWeb
{
	[JsonProperty("buyerUserAgent")]
	public string? BuyerUserAgent { get; set; }

	[JsonProperty("isIncognito")]
	public bool? IsIncognito { get; set; }
}
