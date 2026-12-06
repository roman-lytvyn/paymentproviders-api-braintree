using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchTimestampInput</c> input.</summary>
public class SearchTimestampInput
{
	[JsonProperty("greaterThanOrEqualTo")]
	public string? GreaterThanOrEqualTo { get; set; }

	[JsonProperty("lessThanOrEqualTo")]
	public string? LessThanOrEqualTo { get; set; }
}
