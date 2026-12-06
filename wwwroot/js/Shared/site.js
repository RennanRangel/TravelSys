document.addEventListener("DOMContentLoaded", function () {
  function initDropdown(btnId, menuId, wrapperId) {
    const btn = document.getElementById(btnId);
    const menu = document.getElementById(menuId);
    if (!btn || !menu) return;
    const wrapper = btn.closest(".user-dropdown");

    btn.addEventListener("click", function (e) {
      e.stopPropagation();
      const isOpen = wrapper.classList.toggle("open");
      btn.setAttribute("aria-expanded", String(isOpen));
    });
  }
  initDropdown("userDropdownBtnJadoo", "userDropdownMenuJadoo");
  initDropdown("userDropdownBtn", "userDropdownMenu");
  initDropdown("userDropdownBtnFlight", "userDropdownMenuFlight");
  initDropdown("userDropdownBtnHotel", "userDropdownMenuHotel");
  initDropdown("userDropdownBtnAccount", "userDropdownMenuAccount");
  document.addEventListener("click", function () {
    document.querySelectorAll(".user-dropdown.open").forEach(function (el) {
      el.classList.remove("open");
      el.querySelector('[aria-expanded="true"]')?.setAttribute("aria-expanded", "false");
    });
  });
});
