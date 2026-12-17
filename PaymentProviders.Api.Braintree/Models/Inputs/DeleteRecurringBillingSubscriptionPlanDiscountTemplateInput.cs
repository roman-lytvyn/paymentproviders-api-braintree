using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteRecurringBillingSubscriptionPlanDiscountTemplateInput</c> input.</summary>
public class DeleteRecurringBillingSubscriptionPlanDiscountTemplateInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("id")]
	public string? Id { get; set; }
}
