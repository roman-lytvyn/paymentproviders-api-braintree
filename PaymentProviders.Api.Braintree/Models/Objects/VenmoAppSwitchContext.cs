using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoAppSwitchContext</c> type.</summary>
public class VenmoAppSwitchContext
{
	[JsonProperty("mobileWeb")]
	public VenmoAppSwitchMobileWeb? MobileWeb { get; set; }
}
