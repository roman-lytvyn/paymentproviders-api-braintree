using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoAppSwitchContextInput</c> input.</summary>
public class VenmoAppSwitchContextInput
{
	[JsonProperty("mobileWeb")]
	public VenmoAppSwitchMobileWebInput? MobileWeb { get; set; }
}
