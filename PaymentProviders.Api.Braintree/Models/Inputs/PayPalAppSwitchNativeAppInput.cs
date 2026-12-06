using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalAppSwitchNativeAppInput</c> input.</summary>
public class PayPalAppSwitchNativeAppInput
{
	[JsonProperty("osType")]
	public string? OsType { get; set; }

	[JsonProperty("osVersion")]
	public string? OsVersion { get; set; }

	[JsonProperty("returnAppUrl")]
	public string? ReturnAppUrl { get; set; }

	[JsonProperty("cancelAppUrl")]
	public string? CancelAppUrl { get; set; }

	[JsonProperty("fallbackUrlScheme")]
	public string? FallbackUrlScheme { get; set; }
}
