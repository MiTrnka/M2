using KCollect.Shared;
using kCollectMobileClient.Services.Interface;
using Newtonsoft.Json;
using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace kCollectMobileClient.Services;

public class UserLoginData : IUserLoginData
{
    public JwtSecurityToken? JwtSecurityToken
    {
        get => GetValue<JwtSecurityToken?>(nameof(JwtSecurityToken), default);
        set
        {
            SetValue<JwtSecurityToken?>(nameof(JwtSecurityToken), value);
            if (value != default)
            {
                var claims = value.Claims.ToDictionary(c => c.Type);

                if (claims.TryGetValue(ClaimTypes.Name, out var claimUserName)) UserName = claimUserName.Value;
                if (claims.TryGetValue(JwtCustomClaimNames.FirstName, out var claimFirstName)) FirstName = claimFirstName.Value;
                if (claims.TryGetValue(JwtCustomClaimNames.LastName, out var claimLastName)) LastName = claimLastName.Value;
                if (claims.TryGetValue(JwtCustomClaimNames.TenantName, out var claimTenantName)) TenantName = claimTenantName.Value;
                if (claims.TryGetValue(JwtCustomClaimNames.UserId, out var userId)) UserId = userId.Value;
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(JwtSecurityToken)));
        }
    }

    public string FirstName
    {
        get => GetValue(nameof(FirstName), (string?)null) ?? string.Empty;
        set
        {
            SetValue(nameof(FirstName), value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FirstName)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FullName)));
        }
    }

    public string LastName
    {
        get => GetValue(nameof(LastName), (string?)null) ?? string.Empty;
        set
        {
            SetValue(nameof(LastName), value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LastName)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FullName)));
        }
    }

    public string UserName
    {
        get => GetValue(nameof(UserName), (string?)null) ?? string.Empty;
        set
        {
            SetValue(nameof(UserName), value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(UserName)));
        }
    }

    public string FullName => $"{FirstName} {LastName}";

    public string TenantName
    {
        get => GetValue(nameof(TenantName), (string?)null) ?? string.Empty;
        set
        {
            SetValue(nameof(TenantName), value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TenantName)));
        }
    }

    public string UserId
    {
        get => GetValue(nameof(UserId), (string?)null) ?? string.Empty;
        set
        {
            SetValue(nameof(UserId), value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(UserId)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private static T GetValue<T>(string key, T defaultValue)
    {
        if (!Preferences.ContainsKey(key)) return defaultValue;
        return JsonConvert.DeserializeObject<T>(Preferences.Get(key, string.Empty)) ?? defaultValue;
    }

    private static JwtSecurityToken? GetValue<T>(string key, JwtSecurityToken? defaultValue)
    {
        if (!Preferences.ContainsKey(key)) return defaultValue;
        try
        {
            var rawJwtToken = Preferences.Get(key, string.Empty);
            return new JwtSecurityTokenHandler().ReadJwtToken(rawJwtToken) ?? defaultValue;
        }
        catch { return defaultValue; }
    }

    private static void SetValue<T>(string key, T value)
    {
        Preferences.Set(key, JsonConvert.SerializeObject(value));
    }

    private static void SetValue<T>(string key, JwtSecurityToken? value) where T : JwtSecurityToken?
    {
        Preferences.Set(key, value?.RawData);
    }

    public void ClearData()
    {
        JwtSecurityToken = null;
        FirstName = string.Empty;
        LastName = string.Empty;
        UserName = string.Empty;
        TenantName = string.Empty;
    }
}
