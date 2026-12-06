using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionDescriptor</c> type.</summary>
public class TransactionDescriptor
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("phone")]
	public string? Phone { get; set; }

	[JsonProperty("url")]
	public string? Url { get; set; }
}
