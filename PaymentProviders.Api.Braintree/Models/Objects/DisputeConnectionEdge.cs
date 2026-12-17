using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisputeConnectionEdge</c> type.</summary>
public class DisputeConnectionEdge
{
	[JsonProperty("cursor")]
	public string? Cursor { get; set; }

	[JsonProperty("node")]
	public Dispute? Node { get; set; }
}
