using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>PayPal operations.</summary>
public partial class PayPalService
{
	private readonly BraintreeTransport _transport;

	internal PayPalService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>authorizePayPalAccount</c> mutation.</summary>
	public Task<BraintreeResponse<PayPalTransactionPayload>> AuthorizePayPalAccountAsync(AuthorizePayPalAccountInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<PayPalTransactionPayload>("authorizePayPalAccount", PayPalDocuments.AuthorizePayPalAccount, PayPalDocuments.AuthorizePayPalAccountSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>chargePayPalAccount</c> mutation.</summary>
	public Task<BraintreeResponse<PayPalTransactionPayload>> ChargePayPalAccountAsync(ChargePayPalAccountInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<PayPalTransactionPayload>("chargePayPalAccount", PayPalDocuments.ChargePayPalAccount, PayPalDocuments.ChargePayPalAccountSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>tokenizePayPalOneTimePayment</c> mutation.</summary>
	public Task<BraintreeResponse<TokenizePayPalOneTimePaymentPayload>> TokenizePayPalOneTimePaymentAsync(TokenizePayPalOneTimePaymentInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TokenizePayPalOneTimePaymentPayload>("tokenizePayPalOneTimePayment", PayPalDocuments.TokenizePayPalOneTimePayment, PayPalDocuments.TokenizePayPalOneTimePaymentSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>createPayPalOneTimePayment</c> mutation.</summary>
	public Task<BraintreeResponse<CreatePayPalOneTimePaymentPayload>> CreatePayPalOneTimePaymentAsync(CreatePayPalOneTimePaymentInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreatePayPalOneTimePaymentPayload>("createPayPalOneTimePayment", PayPalDocuments.CreatePayPalOneTimePayment, PayPalDocuments.CreatePayPalOneTimePaymentSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updatePayPalOneTimePayment</c> mutation.</summary>
	public Task<BraintreeResponse<UpdatePayPalOneTimePaymentPayload>> UpdatePayPalOneTimePaymentAsync(UpdatePayPalOneTimePaymentInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<UpdatePayPalOneTimePaymentPayload>("updatePayPalOneTimePayment", PayPalDocuments.UpdatePayPalOneTimePayment, PayPalDocuments.UpdatePayPalOneTimePaymentSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>tokenizePayPalBillingAgreement</c> mutation.</summary>
	public Task<BraintreeResponse<TokenizePayPalBillingAgreementPayload>> TokenizePayPalBillingAgreementAsync(TokenizePayPalBillingAgreementInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TokenizePayPalBillingAgreementPayload>("tokenizePayPalBillingAgreement", PayPalDocuments.TokenizePayPalBillingAgreement, PayPalDocuments.TokenizePayPalBillingAgreementSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>createPayPalBillingAgreement</c> mutation.</summary>
	public Task<BraintreeResponse<CreatePayPalBillingAgreementPayload>> CreatePayPalBillingAgreementAsync(CreatePayPalBillingAgreementInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreatePayPalBillingAgreementPayload>("createPayPalBillingAgreement", PayPalDocuments.CreatePayPalBillingAgreement, PayPalDocuments.CreatePayPalBillingAgreementSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>vaultPayPalBillingAgreement</c> mutation.</summary>
	public Task<BraintreeResponse<VaultPayPalBillingAgreementPayload>> VaultPayPalBillingAgreementAsync(VaultPayPalBillingAgreementInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<VaultPayPalBillingAgreementPayload>("vaultPayPalBillingAgreement", PayPalDocuments.VaultPayPalBillingAgreement, PayPalDocuments.VaultPayPalBillingAgreementSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>createBillingAgreementJwt</c> mutation.</summary>
	public Task<BraintreeResponse<CreateBillingAgreementJwtPayload>> CreateBillingAgreementJwtAsync(CreateBillingAgreementJwtInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreateBillingAgreementJwtPayload>("createBillingAgreementJwt", PayPalDocuments.CreateBillingAgreementJwt, PayPalDocuments.CreateBillingAgreementJwtSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>generateEditFundingInstrumentUrl</c> mutation.</summary>
	public Task<BraintreeResponse<GenerateEditFundingInstrumentUrlPayload>> GenerateEditFundingInstrumentUrlAsync(GenerateEditFundingInstrumentUrlInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<GenerateEditFundingInstrumentUrlPayload>("generateEditFundingInstrumentUrl", PayPalDocuments.GenerateEditFundingInstrumentUrl, PayPalDocuments.GenerateEditFundingInstrumentUrlSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>paypalBillingAgreementDetails</c> query.</summary>
	public Task<BraintreeResponse<PayPalBillingAgreementDetailsPayload>> GetBillingAgreementDetailsAsync(PayPalBillingAgreementDetailsInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<PayPalBillingAgreementDetailsPayload>("paypalBillingAgreementDetails", PayPalDocuments.PaypalBillingAgreementDetails, PayPalDocuments.PaypalBillingAgreementDetailsSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>paypalOrderDetails</c> query.</summary>
	public Task<BraintreeResponse<PayPalOrderDetailsPayload>> GetOrderDetailsAsync(PayPalOrderDetailsInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<PayPalOrderDetailsPayload>("paypalOrderDetails", PayPalDocuments.PaypalOrderDetails, PayPalDocuments.PaypalOrderDetailsSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);
}
