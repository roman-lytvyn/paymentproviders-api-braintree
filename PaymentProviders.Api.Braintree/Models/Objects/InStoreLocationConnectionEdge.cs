using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreLocationConnectionEdge</c> type.</summary>
public class InStoreLocationConnectionEdge
{
	[JsonProperty("cursor")]
	public string? Cursor { get; set; }

	[JsonProperty("node")]
	public InStoreLocation? Node { get; set; }
}
