using System.Net.Http.Json;
using Gims.Contracts.Policy;

public class PolicyApiClient
{
    private readonly HttpClient _http;

    public PolicyApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<Guid> CreatePolicy(CreatePolicyRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/policies", request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<CreatePolicyResponse>();

        return result!.PolicyId;
    }

    public async Task<List<PolicyVm>> GetPolicies()
    {
        return await _http.GetFromJsonAsync<List<PolicyVm>>("api/policies")
               ?? new List<PolicyVm>();
    }
}