using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentSourceInput</c> input.</summary>
public class SearchPaymentSourceInput
{
	[JsonProperty("in")]
	public List<string>? In { get; set; }
}
