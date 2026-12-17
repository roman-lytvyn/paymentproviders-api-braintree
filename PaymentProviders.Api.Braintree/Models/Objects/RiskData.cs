using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RiskData</c> type.</summary>
public class RiskData
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("decision")]
	public string? Decision { get; set; }

	[JsonProperty("decisionReasons")]
	public List<string>? DecisionReasons { get; set; }

	[JsonProperty("reasonDetails")]
	public List<ReasonDetail>? ReasonDetails { get; set; }

	[JsonProperty("deviceDataCaptured")]
	public bool? DeviceDataCaptured { get; set; }

	[JsonProperty("fraudServiceProvider")]
	public string? FraudServiceProvider { get; set; }

	[JsonProperty("liabilityShift")]
	public LiabilityShift? LiabilityShift { get; set; }

	[JsonProperty("score")]
	public long? Score { get; set; }
}
