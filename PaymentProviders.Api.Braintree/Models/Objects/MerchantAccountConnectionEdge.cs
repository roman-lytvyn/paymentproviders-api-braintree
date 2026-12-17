using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MerchantAccountConnectionEdge</c> type.</summary>
public class MerchantAccountConnectionEdge
{
	[JsonProperty("cursor")]
	public string? Cursor { get; set; }

	[JsonProperty("node")]
	public MerchantAccount? Node { get; set; }
}
