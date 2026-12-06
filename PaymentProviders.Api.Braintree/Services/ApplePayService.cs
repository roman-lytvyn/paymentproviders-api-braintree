using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Apple Pay operations.</summary>
public partial class ApplePayService
{
	private readonly BraintreeTransport _transport;

	internal ApplePayService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>registerApplePayDomains</c> mutation.</summary>
	public Task<BraintreeResponse<RegisterApplePayDomainsPayload>> RegisterApplePayDomainsAsync(RegisterApplePayDomainsInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RegisterApplePayDomainsPayload>("registerApplePayDomains", ApplePayDocuments.RegisterApplePayDomains, ApplePayDocuments.RegisterApplePayDomainsSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>unregisterApplePayDomain</c> mutation.</summary>
	public Task<BraintreeResponse<UnregisterApplePayDomainPayload>> UnregisterApplePayDomainAsync(UnregisterApplePayDomainInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<UnregisterApplePayDomainPayload>("unregisterApplePayDomain", ApplePayDocuments.UnregisterApplePayDomain, ApplePayDocuments.UnregisterApplePayDomainSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>applePayRegisteredDomains</c> query.</summary>
	public Task<BraintreeResponse<ApplePayRegisteredDomainsPayload>> ListRegisteredDomainsAsync(BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<ApplePayRegisteredDomainsPayload>("applePayRegisteredDomains", ApplePayDocuments.ApplePayRegisteredDomains, ApplePayDocuments.ApplePayRegisteredDomainsSelection, null, requestOptions, cancellationToken);

	/// <summary>The <c>tokenizeApplePayCard</c> mutation.</summary>
	public Task<BraintreeResponse<TokenizeApplePayCardPayload>> TokenizeApplePayCardAsync(TokenizeApplePayCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TokenizeApplePayCardPayload>("tokenizeApplePayCard", ApplePayDocuments.TokenizeApplePayCard, ApplePayDocuments.TokenizeApplePayCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>createApplePayWebSession</c> mutation.</summary>
	public Task<BraintreeResponse<CreateApplePayWebSessionPayload>> CreateApplePayWebSessionAsync(CreateApplePayWebSessionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreateApplePayWebSessionPayload>("createApplePayWebSession", ApplePayDocuments.CreateApplePayWebSession, ApplePayDocuments.CreateApplePayWebSessionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);
}
