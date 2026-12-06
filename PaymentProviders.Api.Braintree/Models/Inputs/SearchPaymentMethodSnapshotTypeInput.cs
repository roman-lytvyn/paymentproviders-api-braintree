using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentMethodSnapshotTypeInput</c> input.</summary>
public class SearchPaymentMethodSnapshotTypeInput
{
	[JsonProperty("is")]
	public string? Is { get; set; }

	[JsonProperty("in")]
	public List<string>? In { get; set; }
}
