using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreChoiceInput</c> input.</summary>
public class InStoreChoiceInput
{
	[JsonProperty("primaryText")]
	public string? PrimaryText { get; set; }

	[JsonProperty("secondaryText")]
	public string? SecondaryText { get; set; }

	[JsonProperty("style")]
	public string? Style { get; set; }
}
