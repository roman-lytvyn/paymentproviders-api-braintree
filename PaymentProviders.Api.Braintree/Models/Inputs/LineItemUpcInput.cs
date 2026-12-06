using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>LineItemUpcInput</c> input.</summary>
public class LineItemUpcInput
{
	[JsonProperty("upcCode")]
	public string? UpcCode { get; set; }

	[JsonProperty("upcType")]
	public string? UpcType { get; set; }
}
