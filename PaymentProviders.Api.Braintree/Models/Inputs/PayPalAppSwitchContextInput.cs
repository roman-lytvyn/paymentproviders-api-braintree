using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalAppSwitchContextInput</c> input.</summary>
public class PayPalAppSwitchContextInput
{
	[JsonProperty("nativeApp")]
	public PayPalAppSwitchNativeAppInput? NativeApp { get; set; }

	[JsonProperty("mobileWeb")]
	public PayPalAppSwitchMobileWebInput? MobileWeb { get; set; }
}
