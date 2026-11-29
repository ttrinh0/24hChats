const themeDropdown = document.getElementById("room-theme");
const themePreview = document.getElementById("theme-preview");

themeDropdown.addEventListener("change", (e) => {
  var colour = themeDropdown.value;
  themePreview.classList = `theme-preview chat-theme-${colour}`;
});
