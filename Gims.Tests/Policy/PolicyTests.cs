using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace Gims.Tests.Integration.Policy;

public class PolicyTests : IClassFixture<TestAppFactory>
{
    private readonly HttpClient _client;

    public PolicyTests(TestAppFactory factory)
    {
        _client = factory.CreateClient();
    }
}