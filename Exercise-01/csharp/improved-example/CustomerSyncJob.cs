using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Workshop.CodeReadability.Improved;

public class CustomerSyncJob
{
    private const string SessionHeader = "B1S-Session";
    private const string WebshopSource = "WEB";

    public SyncResult SynchronizeCustomers(
        IEnumerable<Dictionary<string, object>> webshopCustomers,
        string serviceLayerBaseUrl,
        string sessionId,
        bool allowFrozenCustomers)
    {
        using var httpClient = new HttpClient();
        var result = new SyncResult();

        foreach (var customerRow in webshopCustomers)
        {
            var customer = MapCustomer(customerRow);

            if (customer.IsFrozen && !allowFrozenCustomers)
            {
                result.Skipped++;
                continue;
            }

            var payload = BuildBusinessPartnerPayload(customer);
            var syncSucceeded = CreateOrUpdateBusinessPartner(httpClient, serviceLayerBaseUrl, sessionId, customer.CardCode, payload);

            if (!syncSucceeded)
            {
                result.Failed++;
                continue;
            }

            CreateSyncNoteWhenEmailExists(httpClient, serviceLayerBaseUrl, sessionId, customer);
            result.Succeeded++;
        }

        return result;
    }

    private static Customer MapCustomer(Dictionary<string, object> row)
    {
        var cardCode = ReadString(row, "CardCode");

        return new Customer(
            string.IsNullOrWhiteSpace(cardCode) ? $"CUST-{DateTime.UtcNow.Ticks}" : cardCode,
            DefaultIfEmpty(ReadString(row, "Name"), "Unknown Webshop Customer"),
            ReadString(row, "Email"),
            DefaultIfEmpty(ReadString(row, "Country"), "DE"),
            DefaultIfEmpty(ReadString(row, "Group"), "C"),
            ReadString(row, "Frozen") == "Y");
    }

    private static string BuildBusinessPartnerPayload(Customer customer)
    {
        var payload = new
        {
            CardCode = customer.CardCode,
            CardName = customer.Name,
            MailAddress = customer.Email,
            GroupCode = customer.GroupCode,
            Country = customer.Country,
            Currency = GetCurrencyForCountry(customer.Country),
            U_Source = WebshopSource
        };

        return JsonSerializer.Serialize(payload);
    }

    private static bool CreateOrUpdateBusinessPartner(HttpClient httpClient, string baseUrl, string sessionId, string cardCode, string payload)
    {
        var createRequest = BuildRequest(HttpMethod.Post, $"{baseUrl}/BusinessPartners", sessionId, payload);
        var createResponse = httpClient.Send(createRequest);

        if (createResponse.IsSuccessStatusCode)
        {
            return true;
        }

        var responseBody = createResponse.Content.ReadAsStringAsync().Result;
        if (!responseBody.Contains("already exists", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var updateRequest = BuildRequest(new HttpMethod("PATCH"), $"{baseUrl}/BusinessPartners('{cardCode}')", sessionId, payload);
        var updateResponse = httpClient.Send(updateRequest);
        return updateResponse.IsSuccessStatusCode;
    }

    private static void CreateSyncNoteWhenEmailExists(HttpClient httpClient, string baseUrl, string sessionId, Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.Email) || !customer.Email.Contains("@", StringComparison.Ordinal))
        {
            return;
        }

        var payload = JsonSerializer.Serialize(new
        {
            CardCode = customer.CardCode,
            Text = "Synced from webshop"
        });

        var request = BuildRequest(HttpMethod.Post, $"{baseUrl}/Notes", sessionId, payload);
        httpClient.Send(request);
    }

    private static HttpRequestMessage BuildRequest(HttpMethod method, string url, string sessionId, string payload)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Add(SessionHeader, sessionId);
        request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
        return request;
    }

    private static string ReadString(Dictionary<string, object> row, string key)
    {
        return row.ContainsKey(key) ? Convert.ToString(row[key]) ?? string.Empty : string.Empty;
    }

    private static string DefaultIfEmpty(string value, string defaultValue)
    {
        return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
    }

    private static string GetCurrencyForCountry(string country)
    {
        return country switch
        {
            "US" => "USD",
            "CH" => "CHF",
            _ => "EUR"
        };
    }
}

public record Customer(string CardCode, string Name, string Email, string Country, string GroupCode, bool IsFrozen);

public class SyncResult
{
    public int Succeeded { get; set; }

    public int Failed { get; set; }

    public int Skipped { get; set; }
}