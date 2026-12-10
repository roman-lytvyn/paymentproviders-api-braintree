using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

public class AccountTests : TestsBase
{
	[Test]
	public async Task Account_AnswersPingViewerAndConfiguration()
	{
		Assert.That(Ok(await Client.Account.PingAsync()).Value, Is.EqualTo("pong"));
		Assert.That(Ok(await Client.Account.GetViewerAsync()).Value?.Merchant, Is.Not.Null);
		Assert.That(Ok(await Client.Account.GetClientConfigurationAsync()).Value, Is.Not.Null);
		Answered(await Client.Account.SearchRolesAsync(new RoleSearchInput(), first: 5));
		Answered(await Client.Account.SearchBusinessAccountCreationRequestsAsync(new BusinessAccountCreationRequestSearchInput(), first: 5));
	}

	[Test]
	public async Task ClientToken_IsCreated()
	{
		Assert.That(Ok(await Client.ClientTokens.CreateClientTokenAsync()).Value?.ClientToken, Is.Not.Null.And.Not.Empty);
		Answered(await Client.ClientTokens.CreateUniversalAccessTokenAsync(new CreateUniversalAccessTokenInput()));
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
}
