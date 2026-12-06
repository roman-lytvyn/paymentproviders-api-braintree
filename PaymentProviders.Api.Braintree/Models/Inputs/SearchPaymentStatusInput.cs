using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentStatusInput</c> input.</summary>
public class SearchPaymentStatusInput
{
	[JsonProperty("in")]
	public List<string>? In { get; set; }
}
