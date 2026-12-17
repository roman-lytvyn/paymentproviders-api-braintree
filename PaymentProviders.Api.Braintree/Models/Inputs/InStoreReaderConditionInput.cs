using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreReaderConditionInput</c> input.</summary>
public class InStoreReaderConditionInput
{
	[JsonProperty("id")]
	public SearchValueInput? Id { get; set; }

	[JsonProperty("name")]
	public SearchTextValueInput? Name { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("softwareVersion")]
	public SearchTextValueInput? SoftwareVersion { get; set; }

	[JsonProperty("model")]
	public SearchTextValueInput? Model { get; set; }

	[JsonProperty("serialNumber")]
	public SearchTextValueInput? SerialNumber { get; set; }

	[JsonProperty("location")]
	public List<InStoreLocationConditionInput>? Location { get; set; }
}
