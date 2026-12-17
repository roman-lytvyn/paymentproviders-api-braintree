using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchTransactionSourceInput</c> input.</summary>
public class SearchTransactionSourceInput
{
	[JsonProperty("in")]
	public List<string>? In { get; set; }
}
