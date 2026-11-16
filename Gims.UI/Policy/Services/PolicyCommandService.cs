using System.Net.Http.Json;
using Gims.Contracts.Policy;

namespace Gims.UI.Policy.Services;

public class PolicyCommandService
{
    private readonly HttpClient _http;

    public PolicyCommandService(HttpClient http)
    {
        _http = http;
    }

    // ✅ CREATE POLICY
    public async Task<Guid> CreatePolicyAsync(CreatePolicyRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/policies", request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<CreatePolicyResponse>();
        return result!.PolicyId;
    }

    // ✅ CREATE ENDORSEMENT
    public async Task<Guid> CreateEndorsementAsync(
        Guid policyId,
        CreateEndorsementRequest request)
    {
        var response = await _http.PostAsJsonAsync(
            $"api/policies/{policyId}/endorsements",
            request
        );

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<CreateEndorsementResponse>();

        return result!.EndorsementId;
    }

    // ✅ APPROVE
    public async Task ApproveEndorsementAsync(Guid policyId, Guid endorsementId)
    {
        var response = await _http.PostAsync(
            $"api/policies/{policyId}/endorsements/{endorsementId}/approve",
            null);

        response.EnsureSuccessStatusCode();
    }

    // ✅ APPLY
    public async Task MakeEffectiveAsync(Guid policyId, Guid endorsementId)
    {
        var response = await _http.PostAsync(
            $"api/policies/{policyId}/endorsements/{endorsementId}/make-effective",
            null);

        response.EnsureSuccessStatusCode();
    }
}