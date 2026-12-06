using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchDisputeReasonInput</c> input.</summary>
public class SearchDisputeReasonInput
{
	[JsonProperty("in")]
	public List<string>? In { get; set; }
}
