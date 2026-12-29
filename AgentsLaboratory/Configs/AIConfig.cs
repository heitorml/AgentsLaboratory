using Azure;

namespace AgentsLaboratory.Configs
{
    public static class AIConfig
    {
        private static readonly Lazy<(Uri Endpoint, AzureKeyCredential KeyCredential)> s_values =
        new(() =>
        {
            var endpoint = Environment.GetEnvironmentVariable("AIConfig__Endpoint") ?? Environment.GetEnvironmentVariable("AIConfig:Endpoint");
            var key = Environment.GetEnvironmentVariable("AIConfig__APIKey") ?? Environment.GetEnvironmentVariable("AIConfig:APIKey") ?? Environment.GetEnvironmentVariable("AIConfig__KeyCredential");

            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException(
                    "Environment variables 'AIConfig:Endpoint' and 'AIConfig:APIKey' must be set.");
            }

            return (new Uri(endpoint), new AzureKeyCredential(key));
        }, isThreadSafe: true);

        public static Uri Endpoint => s_values.Value.Endpoint;
        public static AzureKeyCredential KeyCredential => s_values.Value.KeyCredential;
        public static string ModelDeployment => Environment.GetEnvironmentVariable("FOUNDRY_MODEL") ?? Environment.GetEnvironmentVariable("AIConfig__DeploymentName") ?? "gpt-4.1-mini";
        public static string? FoundryProjectEndpoint =>
            Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
        public static string FoundryModel =>
            Environment.GetEnvironmentVariable("FOUNDRY_MODEL") ?? ModelDeployment;
        public static (Uri Endpoint, AzureKeyCredential KeyCredential) GetValues() => s_values.Value;
    }
}
