using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RiskDataInput</c> input.</summary>
public class RiskDataInput
{
	[JsonProperty("customerBrowser")]
	public string? CustomerBrowser { get; set; }

	[JsonProperty("customerIp")]
	public string? CustomerIp { get; set; }

	[JsonProperty("deviceData")]
	public string? DeviceData { get; set; }
}
