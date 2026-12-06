using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStorePrintImageInput</c> input.</summary>
public class InStorePrintImageInput
{
	[JsonProperty("value")]
	public string? Value { get; set; }

	[JsonProperty("endOfLineFlag")]
	public bool? EndOfLineFlag { get; set; }

	[JsonProperty("alignment")]
	public string? Alignment { get; set; }
}
