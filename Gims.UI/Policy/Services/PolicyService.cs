using System.Net.Http.Json;
using Gims.Contracts.Policy;

namespace Gims.UI.Policy.Services
{
    public class PolicyService
    {
        private readonly HttpClient _http;

        public PolicyService(HttpClient http)
        {
            _http = http;
        }

        // ✅ GET ALL POLICIES
        public async Task<List<PolicyVm>> GetPoliciesAsync()
        {
            try
            {
                var result = await _http.GetFromJsonAsync<List<PolicyVm>>("api/policies");
                return result ?? new List<PolicyVm>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API ERROR: {ex.Message}");
                return new List<PolicyVm>();
            }
        }

        // ✅ GET POLICY BY ID (simple Phase 1 version)
        public async Task<PolicyVm?> GetPolicyByIdAsync(Guid policyId)
        {
            var policies = await GetPoliciesAsync();
            return policies.FirstOrDefault(p => p.PolicyId == policyId);
        }

        // ✅ CREATE POLICY
        public async Task<Guid> CreatePolicyAsync(CreatePolicyRequest request)
        {
            var response = await _http.PostAsJsonAsync("api/policies", request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<CreatePolicyResponse>();

            return result!.PolicyId;
        }

        // ✅ CREATE ENDORSEMENT
        public async Task<Guid> CreateEndorsementAsync(Guid policyId)
        {
            var response = await _http.PostAsync(
                $"api/policies/{policyId}/endorsements",
                null);

            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<CreateEndorsementResponse>();

            return result!.EndorsementId;
        }

        // ✅ APPROVE ENDORSEMENT
        public async Task ApproveEndorsementAsync(Guid policyId, Guid endorsementId)
        {
            var response = await _http.PostAsync(
                $"api/policies/{policyId}/endorsements/{endorsementId}/approve",
                null);

            response.EnsureSuccessStatusCode();
        }

        // ✅ GET POLICY SUMMARY (for workspace)
        public async Task<PolicySummaryDto> GetPolicySummaryAsync(Guid policyId)
        {
            var result = await _http.GetFromJsonAsync<PolicySummaryDto>(
                $"api/policies/{policyId}/summary");

            if (result == null)
                throw new Exception("Summary not found");

            return result;
        }

        public async Task MakeEffectiveAsync(Guid policyId, Guid endorsementId)
        {
            var response = await _http.PostAsync(
                $"api/policies/{policyId}/endorsements/{endorsementId}/make-effective",
                null);

            response.EnsureSuccessStatusCode();
        }
    }
}
