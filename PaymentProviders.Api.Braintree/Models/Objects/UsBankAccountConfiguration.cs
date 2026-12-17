using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UsBankAccountConfiguration</c> type.</summary>
public class UsBankAccountConfiguration
{
	[JsonProperty("routeId")]
	public string? RouteId { get; set; }
}
