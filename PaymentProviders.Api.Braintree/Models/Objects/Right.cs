using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>Right</c> type.</summary>
public class Right
{
	[JsonProperty("name")]
	public string? Name { get; set; }
}
