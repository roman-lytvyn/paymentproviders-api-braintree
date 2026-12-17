using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ClientSDKMetadata</c> type.</summary>
public class ClientSDKMetadata
{
	[JsonProperty("platform")]
	public string? Platform { get; set; }

	[JsonProperty("sessionId")]
	public string? SessionId { get; set; }

	[JsonProperty("version")]
	public string? Version { get; set; }

	[JsonProperty("integration")]
	public string? Integration { get; set; }
}
