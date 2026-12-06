using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>LineItemUpc</c> type.</summary>
public class LineItemUpc
{
	[JsonProperty("upcCode")]
	public string? UpcCode { get; set; }

	[JsonProperty("upcType")]
	public string? UpcType { get; set; }
}
