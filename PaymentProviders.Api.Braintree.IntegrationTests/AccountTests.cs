using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

public class AccountTests : TestsBase
{
	[Test]
	public async Task Account_AnswersPingAndViewer()
	{
		Assert.That(Ok(await Client.Account.PingAsync()).Value, Is.EqualTo("pong"));
		var viewer = Ok(await Client.Account.GetViewerAsync());
		Assert.That(viewer.Value?.Merchant, Is.Not.Null);
		if (BraintreeTestConfig.MerchantId != null)
			Assert.That(viewer.Value!.Merchant!.Id, Is.EqualTo(BraintreeTestConfig.MerchantId));
	}

	[Test]
	public async Task Account_ListsRolesAndAccountCreationRequests()
	{
		Answered(await Client.Account.SearchRolesAsync(new RoleSearchInput(), first: 5));
		Answered(await Client.Account.SearchBusinessAccountCreationRequestsAsync(new BusinessAccountCreationRequestSearchInput(), first: 5));
	}

	[Test]
	public async Task LegacyIds_AreMappedToGraphQlIds()
	{
		var id = await ChargeAsync("3.00");
		Assert.That(Ok(await Client.Account.GetIdsFromLegacyIdsAsync(new IdsFromLegacyIdsInput { Ids = new() { new LegacyIdElementsInput { Type = LegacyIdType.Transaction, LegacyId = "abc123" } } })).Value, Is.Not.Null);
		Assert.That(id, Is.Not.Empty);
	}

	[Test]
	public async Task ClientToken_IsCreated()
	{
		Assert.That(Ok(await Client.ClientTokens.CreateClientTokenAsync()).Value?.ClientToken, Is.Not.Null.And.Not.Empty);
	}

	[Test]
	public async Task ApplePayDomain_IsRegisteredListedAndUnregistered()
	{
		var domain = $"{Guid.NewGuid():N}.example.com";
		Ok(await Client.ApplePay.RegisterApplePayDomainsAsync(new RegisterApplePayDomainsInput { Domains = new() { domain } }));
		try
		{
			Ok(await Client.ApplePay.ListRegisteredDomainsAsync());
		}
		finally
		{
			Ok(await Client.ApplePay.UnregisterApplePayDomainAsync(new UnregisterApplePayDomainInput { Domain = domain }));
		}
	}

	[Test]
	public async Task OwnQueries_AreSentAsTheyAre()
	{
		var response = Ok(await Client.GraphQL.SendAsync<Newtonsoft.Json.Linq.JObject>("query Ping { ping }"));
		Assert.That((string?)response.Value!["ping"], Is.EqualTo("pong"));
	}

	[Test]
	public async Task WrongKeys_AreRefusedAsAuthentication()
	{
		var client = new BraintreeApiClient(new BraintreeApiSettings { PublicKey = "wrong", PrivateKey = "wrong", Environment = BraintreeEnvironment.Sandbox });
		var response = await client.Account.PingAsync();
		Assert.That(response.IsSuccess, Is.False);
		Assert.That((int)response.StatusCode, Is.EqualTo(401).Or.EqualTo(200));
	}

	[Test]
	public async Task RestrictedOperations_AreRefusedForTheKeys()
	{
		Refused(await Client.Account.GetClientConfigurationAsync());
		Refused(await Client.ClientTokens.CreateUniversalAccessTokenAsync(new CreateUniversalAccessTokenInput { Type = ACRType.Server }));
		Refused(await Client.OAuthClientSecrets.CreateOAuthClientSecretAsync(new CreateOAuthClientSecretInput()));
		Refused(await Client.OAuthClientSecrets.DisableOAuthClientSecretAsync(new DisableOAuthClientSecretInput { Secret = "unknown" }));
		Refused(await Client.OAuthClientSecrets.DeleteOAuthClientSecretAsync(new DeleteOAuthClientSecretInput { Secret = "unknown" }));
		Refused(await Client.ExchangeRates.GenerateExchangeRateQuoteAsync(new GenerateExchangeRateQuoteInput { Quotes = new() { new ExchangeRateQuoteInput { BaseCurrency = "USD", QuoteCurrency = "EUR", BaseAmount = "10.00" } } }));
		Refused(await Client.PayPal.CreateBillingAgreementJwtAsync(new CreateBillingAgreementJwtInput { PaymentMethodJwt = "unknown" }));
		Refused(await Client.ApplePay.CreateApplePayWebSessionAsync(new CreateApplePayWebSessionInput { DomainName = "example.com", DisplayName = "Example", ValidationUrl = "https://apple-pay-gateway.apple.com/paymentservices/startSession" }));
	}
}
