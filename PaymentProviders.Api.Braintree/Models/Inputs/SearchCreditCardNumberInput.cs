using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchCreditCardNumberInput</c> input.</summary>
public class SearchCreditCardNumberInput
{
	[JsonProperty("startsWith")]
	public string? StartsWith { get; set; }

	[JsonProperty("endsWith")]
	public string? EndsWith { get; set; }
}
