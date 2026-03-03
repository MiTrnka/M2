using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;

namespace kCollectMobileClient.Services.Interface;

public interface IUserLoginData : INotifyPropertyChanged
{
    JwtSecurityToken? JwtSecurityToken { get; set; }

    string FirstName { get; set; }
    string LastName { get; set; }
    string TenantName { get; set; }
    string UserName { get; set; }
    string FullName { get; }
    string UserId { get; }
    void ClearData();
}