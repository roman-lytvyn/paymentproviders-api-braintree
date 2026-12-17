using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStorePrintContentInput</c> input.</summary>
public class InStorePrintContentInput
{
	[JsonProperty("text")]
	public InStorePrintTextInput? Text { get; set; }

	[JsonProperty("image")]
	public InStorePrintImageInput? Image { get; set; }
}
