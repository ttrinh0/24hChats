// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.


using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Chats24h.Data;
using Chats24h.Models;

namespace Chats24h.Areas.Identity.Pages.Account.Manage;

public class IndexModel : PageModel
{
    private readonly UserManager<ChatUser> _userManager;
    private readonly SignInManager<ChatUser> _signInManager;
    private readonly ApplicationDbContext _context;

    public IndexModel(
        UserManager<ChatUser> userManager,
        SignInManager<ChatUser> signInManager,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    [TempData]
    public string? StatusMessage { get; set; }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    [BindProperty]
    public InputModel Input { get; set; } = default!;

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    public class InputModel
    {
        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }
        [Display(Name = "Nickname")]
        public string? Nickname { get; set; }
        [Display(Name = "Colour")]
        public string? Colour { get; set; }
        [Display(Name = "Text Size")]
        public string? Size { get; set; }
        [Display(Name = "Status")]
        public string? Status { get; set; }
        [Display(Name = "Theme")]
        public string? Theme { get; set; }
    }

    private async Task LoadAsync(ChatUser user)
    {
        var userName = await _userManager.GetUserNameAsync(user);
        var phoneNumber = await _userManager.GetPhoneNumberAsync(user);

        Username = userName;

        Input = new InputModel
        {
            PhoneNumber = phoneNumber,
            Nickname = user.Nickname,
            Colour = user.Colour,
            Size = user.Size,
            Status = user.Status,
            Theme = user.ThemeOverride
        };
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        await LoadAsync(user);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        if (!ModelState.IsValid)
        {
            await LoadAsync(user);
            return Page();
        }

        var phoneNumber = await _userManager.GetPhoneNumberAsync(user);
        if (Input.PhoneNumber != phoneNumber)
        {
            var setPhoneResult = await _userManager.SetPhoneNumberAsync(user, Input.PhoneNumber);
            if (!setPhoneResult.Succeeded)
            {
                StatusMessage = "Unexpected error when trying to set phone number.";
                return RedirectToPage();
            }
        }

        if (Input.Nickname != user.Nickname)
        {
            user.Nickname = Input.Nickname ?? "";
        }
        if (Input.Colour != user.Colour)
        {
            user.Colour = Input.Colour ?? "default";
        }
        if (Input.Size != user.Size)
        {
            user.Size = Input.Size ?? "default";
        }
        if (Input.Status != user.Status)
        {
            user.Status = Input.Status ?? "Online";
        }
        if (Input.Theme != user.ThemeOverride)
        {
            user.ThemeOverride = Input.Theme ?? "";
        }
        Console.WriteLine($"\n\n{Input.Size}\n\n");
        _context.SaveChanges();
        await _signInManager.RefreshSignInAsync(user);
        StatusMessage = "Your profile has been updated";
        return RedirectToPage();
    }
}
