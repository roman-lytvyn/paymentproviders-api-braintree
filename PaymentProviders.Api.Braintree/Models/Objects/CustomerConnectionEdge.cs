using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CustomerConnectionEdge</c> type.</summary>
public class CustomerConnectionEdge
{
	[JsonProperty("cursor")]
	public string? Cursor { get; set; }

	[JsonProperty("node")]
	public Customer? Node { get; set; }
}
