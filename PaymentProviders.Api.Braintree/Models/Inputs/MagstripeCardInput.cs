using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MagstripeCardInput</c> input.</summary>
public class MagstripeCardInput
{
	[JsonProperty("magstripeData")]
	public string? MagstripeData { get; set; }
}
