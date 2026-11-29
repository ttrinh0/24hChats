using System;
using Microsoft.AspNetCore.Identity;

namespace Chats24h.Models;

public class ChatUser : IdentityUser
{
    public string Nickname { get; set; } = "";
    public string Colour { get; set; } = "";
    public string Size { get; set; } = "default";
    public string Status { get; set; } = "online";
    public string ThemeOverride { get; set; } = "off";
}
