using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using TortilhaNaRua.Core.Enums;

namespace TortilhaNaRua.Web.Hubs
{
    public class PedidosHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            if (Context.User.HasClaim("TipoUsuario", TipoUsuario.Admin.ToString()))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "AdminGroup");
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (Context.User.HasClaim("TipoUsuario", TipoUsuario.Admin.ToString()))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, "AdminGroup");
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}
