using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalAppSwitchMobileWebInput</c> input.</summary>
public class PayPalAppSwitchMobileWebInput
{
	[JsonProperty("buyerUserAgent")]
	public string? BuyerUserAgent { get; set; }

	[JsonProperty("returnFlow")]
	public string? ReturnFlow { get; set; }
}
