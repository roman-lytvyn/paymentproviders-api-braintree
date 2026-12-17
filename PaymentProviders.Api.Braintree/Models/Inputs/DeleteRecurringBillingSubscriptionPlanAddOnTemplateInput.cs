using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteRecurringBillingSubscriptionPlanAddOnTemplateInput</c> input.</summary>
public class DeleteRecurringBillingSubscriptionPlanAddOnTemplateInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("id")]
	public string? Id { get; set; }
}
