using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ReasonDetail</c> type.</summary>
public class ReasonDetail
{
	[JsonProperty("code")]
	public string? Code { get; set; }

	[JsonProperty("weight")]
	public decimal? Weight { get; set; }

	[JsonProperty("rank")]
	public long? Rank { get; set; }
}
