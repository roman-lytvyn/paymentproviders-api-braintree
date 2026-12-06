using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>Viewer</c> type.</summary>
public class Viewer
{
	[JsonProperty("user")]
	public User? User { get; set; }

	[JsonProperty("merchant")]
	public Merchant? Merchant { get; set; }

	[JsonProperty("rights")]
	public List<Right>? Rights { get; set; }
}
