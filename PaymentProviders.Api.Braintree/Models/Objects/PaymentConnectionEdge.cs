using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentConnectionEdge</c> type.</summary>
public class PaymentConnectionEdge
{
	[JsonProperty("cursor")]
	public string? Cursor { get; set; }

	[JsonProperty("node")]
	public Payment? Node { get; set; }
}
