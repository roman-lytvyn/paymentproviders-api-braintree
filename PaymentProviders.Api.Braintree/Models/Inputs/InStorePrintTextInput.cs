using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStorePrintTextInput</c> input.</summary>
public class InStorePrintTextInput
{
	[JsonProperty("value")]
	public string? Value { get; set; }

	[JsonProperty("endOfLineFlag")]
	public bool? EndOfLineFlag { get; set; }

	[JsonProperty("alignment")]
	public string? Alignment { get; set; }

	[JsonProperty("textDecoration")]
	public string? TextDecoration { get; set; }

	[JsonProperty("fontWeight")]
	public string? FontWeight { get; set; }

	[JsonProperty("fontStyle")]
	public string? FontStyle { get; set; }

	[JsonProperty("fontSize")]
	public long? FontSize { get; set; }
}
