using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>BusinessAccountCreationRequestConnectionEdge</c> type.</summary>
public class BusinessAccountCreationRequestConnectionEdge
{
	[JsonProperty("cursor")]
	public string? Cursor { get; set; }

	[JsonProperty("node")]
	public BusinessAccountCreationRequest? Node { get; set; }
}
