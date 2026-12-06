using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MerchantAccountCapabilities</c> type.</summary>
public class MerchantAccountCapabilities
{
	[JsonProperty("supportsPublicDescriptors")]
	public bool? SupportsPublicDescriptors { get; set; }
}
