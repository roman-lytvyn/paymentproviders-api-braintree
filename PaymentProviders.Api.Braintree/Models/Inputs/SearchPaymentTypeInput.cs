using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentTypeInput</c> input.</summary>
public class SearchPaymentTypeInput
{
	[JsonProperty("in")]
	public List<string>? In { get; set; }
}
