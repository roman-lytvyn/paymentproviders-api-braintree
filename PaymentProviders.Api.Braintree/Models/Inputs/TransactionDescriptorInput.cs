using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionDescriptorInput</c> input.</summary>
public class TransactionDescriptorInput
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("phone")]
	public string? Phone { get; set; }

	[JsonProperty("url")]
	public string? Url { get; set; }
}
