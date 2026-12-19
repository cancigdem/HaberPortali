using HaberPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace HaberPortali.Hubs
{
    [Authorize(Roles = IdentitySeed.AdminRole)]
    public class GeneralHub : Hub
    {
    }
}
