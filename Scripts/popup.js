document.addEventListener("DOMContentLoaded", function () {

    // user logged in
    const userIcon = document.getElementById("toranoUserIcon");
    const userDropdown = document.getElementById("toranoDropdown");

    // guest
    const guestIcon = document.getElementById("toranoGuestIcon");
    const guestDropdown = document.getElementById("toranoGuestDropdown");

    // event for logged in
    if (userIcon) {
        userIcon.onclick = function (e) {
            e.stopPropagation();
            guestDropdown && (guestDropdown.style.display = "none");
            userDropdown.style.display = userDropdown.style.display === "block" ? "none" : "block";
        };

        userDropdown.onclick = (e) => e.stopPropagation();
    }

    // event for guest
    if (guestIcon) {
        guestIcon.onclick = function (e) {
            e.stopPropagation();
            userDropdown && (userDropdown.style.display = "none");
            guestDropdown.style.display = guestDropdown.style.display === "block" ? "none" : "block";
        };

        guestDropdown.onclick = (e) => e.stopPropagation();
    }

    // click outside => close all
    document.addEventListener("click", function () {
        userDropdown && (userDropdown.style.display = "none");
        guestDropdown && (guestDropdown.style.display = "none");
    });
});
