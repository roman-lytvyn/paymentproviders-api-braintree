using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchDisputeProtectionLevelInput</c> input.</summary>
public class SearchDisputeProtectionLevelInput
{
	[JsonProperty("is")]
	public string? Is { get; set; }

	[JsonProperty("in")]
	public List<string>? In { get; set; }
}
