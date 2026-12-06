using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Recurring billing operations.</summary>
public partial class RecurringBillingService
{
	private readonly BraintreeTransport _transport;

	internal RecurringBillingService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>createRecurringBillingSubscription</c> mutation.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPayload>> CreateRecurringBillingSubscriptionAsync(CreateRecurringBillingSubscriptionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPayload>("createRecurringBillingSubscription", RecurringBillingDocuments.CreateRecurringBillingSubscription, RecurringBillingDocuments.CreateRecurringBillingSubscriptionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateRecurringBillingSubscription</c> mutation.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPayload>> UpdateRecurringBillingSubscriptionAsync(UpdateRecurringBillingSubscriptionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPayload>("updateRecurringBillingSubscription", RecurringBillingDocuments.UpdateRecurringBillingSubscription, RecurringBillingDocuments.UpdateRecurringBillingSubscriptionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>cancelRecurringBillingSubscription</c> mutation.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPayload>> CancelRecurringBillingSubscriptionAsync(CancelRecurringBillingSubscriptionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPayload>("cancelRecurringBillingSubscription", RecurringBillingDocuments.CancelRecurringBillingSubscription, RecurringBillingDocuments.CancelRecurringBillingSubscriptionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>chargeRecurringBillingSubscription</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> ChargeRecurringBillingSubscriptionAsync(ChargeRecurringBillingSubscriptionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("chargeRecurringBillingSubscription", RecurringBillingDocuments.ChargeRecurringBillingSubscription, RecurringBillingDocuments.ChargeRecurringBillingSubscriptionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>recurringBillingSubscriptions</c> query.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionConnection>> SearchSubscriptionsAsync(RecurringBillingSubscriptionSearchInput input, long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionConnection>("recurringBillingSubscriptions", RecurringBillingDocuments.RecurringBillingSubscriptions, RecurringBillingDocuments.RecurringBillingSubscriptionsSelection, new Dictionary<string, object?> { ["input"] = input, ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);

	/// <summary>The <c>createRecurringBillingSubscriptionPlan</c> mutation.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPlanPayload>> CreateRecurringBillingSubscriptionPlanAsync(CreateRecurringBillingSubscriptionPlanInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPlanPayload>("createRecurringBillingSubscriptionPlan", RecurringBillingDocuments.CreateRecurringBillingSubscriptionPlan, RecurringBillingDocuments.CreateRecurringBillingSubscriptionPlanSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateRecurringBillingSubscriptionPlan</c> mutation.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPlanPayload>> UpdateRecurringBillingSubscriptionPlanAsync(UpdateRecurringBillingSubscriptionPlanInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPlanPayload>("updateRecurringBillingSubscriptionPlan", RecurringBillingDocuments.UpdateRecurringBillingSubscriptionPlan, RecurringBillingDocuments.UpdateRecurringBillingSubscriptionPlanSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>deleteRecurringBillingSubscriptionPlan</c> mutation.</summary>
	public Task<BraintreeResponse<DeleteRecurringBillingSubscriptionPlanPayload>> DeleteRecurringBillingSubscriptionPlanAsync(DeleteRecurringBillingSubscriptionPlanInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<DeleteRecurringBillingSubscriptionPlanPayload>("deleteRecurringBillingSubscriptionPlan", RecurringBillingDocuments.DeleteRecurringBillingSubscriptionPlan, RecurringBillingDocuments.DeleteRecurringBillingSubscriptionPlanSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>recurringBillingSubscriptionPlans</c> query.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPlansPayload>> ListPlansAsync(BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPlansPayload>("recurringBillingSubscriptionPlans", RecurringBillingDocuments.RecurringBillingSubscriptionPlans, RecurringBillingDocuments.RecurringBillingSubscriptionPlansSelection, null, requestOptions, cancellationToken);

	/// <summary>The <c>createRecurringBillingSubscriptionPlanAddOnTemplate</c> mutation.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPlanAddOnPayload>> CreateRecurringBillingSubscriptionPlanAddOnTemplateAsync(CreateRecurringBillingSubscriptionPlanAddOnTemplateInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPlanAddOnPayload>("createRecurringBillingSubscriptionPlanAddOnTemplate", RecurringBillingDocuments.CreateRecurringBillingSubscriptionPlanAddOnTemplate, RecurringBillingDocuments.CreateRecurringBillingSubscriptionPlanAddOnTemplateSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateRecurringBillingSubscriptionPlanAddOnTemplate</c> mutation.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPlanAddOnPayload>> UpdateRecurringBillingSubscriptionPlanAddOnTemplateAsync(UpdateRecurringBillingSubscriptionPlanAddOnTemplateInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPlanAddOnPayload>("updateRecurringBillingSubscriptionPlanAddOnTemplate", RecurringBillingDocuments.UpdateRecurringBillingSubscriptionPlanAddOnTemplate, RecurringBillingDocuments.UpdateRecurringBillingSubscriptionPlanAddOnTemplateSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>deleteRecurringBillingSubscriptionPlanAddOnTemplate</c> mutation.</summary>
	public Task<BraintreeResponse<DeleteRecurringBillingSubscriptionPlanAddOnPayload>> DeleteRecurringBillingSubscriptionPlanAddOnTemplateAsync(DeleteRecurringBillingSubscriptionPlanAddOnTemplateInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<DeleteRecurringBillingSubscriptionPlanAddOnPayload>("deleteRecurringBillingSubscriptionPlanAddOnTemplate", RecurringBillingDocuments.DeleteRecurringBillingSubscriptionPlanAddOnTemplate, RecurringBillingDocuments.DeleteRecurringBillingSubscriptionPlanAddOnTemplateSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>recurringBillingSubscriptionPlanAddOns</c> query.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPlanAddOnsPayload>> ListPlanAddOnsAsync(BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPlanAddOnsPayload>("recurringBillingSubscriptionPlanAddOns", RecurringBillingDocuments.RecurringBillingSubscriptionPlanAddOns, RecurringBillingDocuments.RecurringBillingSubscriptionPlanAddOnsSelection, null, requestOptions, cancellationToken);

	/// <summary>The <c>createRecurringBillingSubscriptionPlanDiscountTemplate</c> mutation.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPlanDiscountPayload>> CreateRecurringBillingSubscriptionPlanDiscountTemplateAsync(CreateRecurringBillingSubscriptionPlanDiscountTemplateInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPlanDiscountPayload>("createRecurringBillingSubscriptionPlanDiscountTemplate", RecurringBillingDocuments.CreateRecurringBillingSubscriptionPlanDiscountTemplate, RecurringBillingDocuments.CreateRecurringBillingSubscriptionPlanDiscountTemplateSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateRecurringBillingSubscriptionPlanDiscountTemplate</c> mutation.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPlanDiscountPayload>> UpdateRecurringBillingSubscriptionPlanDiscountTemplateAsync(UpdateRecurringBillingSubscriptionPlanDiscountTemplateInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPlanDiscountPayload>("updateRecurringBillingSubscriptionPlanDiscountTemplate", RecurringBillingDocuments.UpdateRecurringBillingSubscriptionPlanDiscountTemplate, RecurringBillingDocuments.UpdateRecurringBillingSubscriptionPlanDiscountTemplateSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>deleteRecurringBillingSubscriptionPlanDiscountTemplate</c> mutation.</summary>
	public Task<BraintreeResponse<DeleteRecurringBillingSubscriptionPlanDiscountPayload>> DeleteRecurringBillingSubscriptionPlanDiscountTemplateAsync(DeleteRecurringBillingSubscriptionPlanDiscountTemplateInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<DeleteRecurringBillingSubscriptionPlanDiscountPayload>("deleteRecurringBillingSubscriptionPlanDiscountTemplate", RecurringBillingDocuments.DeleteRecurringBillingSubscriptionPlanDiscountTemplate, RecurringBillingDocuments.DeleteRecurringBillingSubscriptionPlanDiscountTemplateSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>recurringBillingSubscriptionPlanDiscounts</c> query.</summary>
	public Task<BraintreeResponse<RecurringBillingSubscriptionPlanDiscountsPayload>> ListPlanDiscountsAsync(BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RecurringBillingSubscriptionPlanDiscountsPayload>("recurringBillingSubscriptionPlanDiscounts", RecurringBillingDocuments.RecurringBillingSubscriptionPlanDiscounts, RecurringBillingDocuments.RecurringBillingSubscriptionPlanDiscountsSelection, null, requestOptions, cancellationToken);
}
