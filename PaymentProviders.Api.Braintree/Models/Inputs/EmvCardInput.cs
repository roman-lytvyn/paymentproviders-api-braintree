using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>EmvCardInput</c> input.</summary>
public class EmvCardInput
{
	[JsonProperty("emvData")]
	public string? EmvData { get; set; }
}
