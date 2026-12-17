using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreReaderConnectionEdge</c> type.</summary>
public class InStoreReaderConnectionEdge
{
	[JsonProperty("cursor")]
	public string? Cursor { get; set; }

	[JsonProperty("node")]
	public InStoreReader? Node { get; set; }
}
