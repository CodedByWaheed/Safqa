using Microsoft.Extensions.Configuration;
using SAFQA_BL.Interface.Auth;
using SAFQA_BL.Interfaces.Auth;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace SAFQA_BL.Services.Auth;

public class HttpSmsSender : ISmsSender
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public HttpSmsSender(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    //public async Task SendAsync(string phone, string message, CancellationToken cancellationToken = default)
    //{
    //    var endpoint = _configuration["Sms:Endpoint"];
    //    var token = _configuration["Sms:ApiToken"];

    //    if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(token))
    //    {
    //        throw new InvalidOperationException(
    //            "SMS provider configuration is incomplete.");
    //    }

    //    using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);

    //    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

    //    request.Content = JsonContent.Create(new
    //    {
    //        to = phone,
    //        message
    //    });

    //    using var response = await _httpClient.SendAsync(request, cancellationToken);

    //    response.EnsureSuccessStatusCode();
    //}

    public async Task SendAsync(string phone, string message, CancellationToken cancellationToken = default)
    {
        var endpoint = _configuration["Sms:Endpoint"];
        var token = _configuration["Sms:ApiToken"];

        if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("SMS provider configuration is incomplete.");

        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);

        request.Headers.Add("x-api-key", token);

        request.Content = JsonContent.Create(new
        {
            recipients = new[] { phone },
            message
        });

        using var response = await _httpClient.SendAsync(request, cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}