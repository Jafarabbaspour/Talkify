var at = document.documentElement.getAttribute("data-layout");
if ((at = "vertical")) {
    // ==============================================================
    // Auto select left navbar
    // ==============================================================

    document.addEventListener("DOMContentLoaded", function () {
        "use strict";
        var isSidebar = document.getElementsByClassName("side-mini-panel");
        if (isSidebar.length > 0) {

            // Pick the one sidebar link for this page and show only its group. Rail icons are tied to their
            // panel by id (mini-3 <-> menu-right-mini-3): several icons share one data-area-name.
            const segments = (path) => path.toLowerCase().split("?")[0].split("#")[0].split("/").filter(Boolean);
            const pageSegments = segments(window.location.pathname);

            // how many leading path parts a link shares with this page: an exact match wins, otherwise the
            // same controller (/Admin/Ticket/Detail/5 belongs to /Admin/Ticket/List)
            const score = (href) => {
                const parts = segments(href);
                if (!parts.length) return 0;
                let shared = 0;
                while (shared < parts.length && shared < pageSegments.length && parts[shared] === pageSegments[shared]) shared++;
                if (shared === parts.length && shared === pageSegments.length) return 1000;
                return shared >= 2 ? shared : 0;
            };

            let best = null;
            let bestScore = 0;
            document.querySelectorAll(".sidebar-nav a.sidebar-link[href]:not(.has-arrow)").forEach((link) => {
                const href = link.getAttribute("href");
                if (!href || href.startsWith("javascript") || href === "#") return;
                const value = score(href);
                if (value > bestScore) { best = link; bestScore = value; }
            });

            const selectGroup = (nav) => {
                document.querySelectorAll(".mini-nav-item").forEach((item) => item.classList.remove("selected"));
                document.querySelectorAll(".sidebar-nav").forEach((item) => item.classList.remove("d-block"));
                nav.classList.add("d-block");
                document.getElementById(nav.id.replace("menu-right-", ""))?.classList.add("selected");
            };

            const firstNav = document.querySelector(".sidebar-nav");
            if (best) {
                const nav = best.closest(".sidebar-nav");
                selectGroup(nav);
                document.querySelectorAll("a.sidebar-link.active").forEach((link) => link.classList.remove("active"));
                best.classList.add("active");
                // open the submenu(s) the link sits in
                let list = best.closest("ul");
                while (list && !list.classList.contains("sidebar-menu") && nav.contains(list)) {
                    list.classList.add("in");
                    list.parentElement?.classList.add("selected");
                    list = list.parentElement?.closest("ul");
                }
                localStorage.setItem("last-active-sidebar-nav", nav.id);
            } else if (firstNav) {
                // a page that is in no menu keeps the group the admin was last in
                selectGroup(document.getElementById(localStorage.getItem("last-active-sidebar-nav") ?? "") ?? firstNav);
            }

            //****************************
            // This is for the multilevel menu
            //****************************
            document.querySelectorAll(".sidebar-menu a").forEach(function (link) {
                link.addEventListener("click", function (e) {
                    const isActive = this.classList.contains("active");
                    const parentUl = this.closest("ul");

                    if (!isActive) {
                        // hide any open menus and remove all other classes
                        parentUl.querySelectorAll("ul").forEach(function (submenu) {
                            submenu.classList.remove("in");
                        });
                        parentUl.querySelectorAll("a").forEach(function (navLink) {
                            navLink.classList.remove("active");
                        });

                        // open our new menu and add the open class
                        const submenu = this.nextElementSibling;
                        if (submenu) {
                            submenu.classList.add("in");
                        }

                        this.classList.add("active");
                    } else {
                        this.classList.remove("active");
                        parentUl.classList.remove("active");
                        const submenu = this.nextElementSibling;
                        if (submenu) {
                            submenu.classList.remove("in");
                        }
                    }
                });
            });

            document
                .querySelectorAll(".sidebar-menu > li > a.has-arrow")
                .forEach(function (link) {
                    link.addEventListener("click", function (e) {
                        e.preventDefault();
                    });
                });

            //****************************
            // This is for show menu
            //****************************

            var closestNav = elements?.closest("nav[class^=sidebar-nav]");
            var menuid = (closestNav && closestNav.id) || "menu-right-mini-1";
            var menu = menuid[menuid.length - 1];

            // document
            //     .getElementById("menu-right-mini-" + menu)
            //     .classList.add("d-block");
            //   document.getElementById("mini-" + menu).classList.add("selected");

            //****************************
            // This is for mini sidebar
            //****************************
            document
                .querySelectorAll("ul.sidebar-menu ul li a.active")
                .forEach(function (link) {
                    link.closest("ul").classList.add("in");
                    link.closest("ul").parentElement.classList.add("selected");
                });

            document
                .querySelectorAll(".mini-nav .mini-nav-item")
                .forEach(function (item) {
                    item.addEventListener("click", function () {
                        var id = this.id;
                        document
                            .querySelectorAll(".mini-nav .mini-nav-item")
                            .forEach(function (navItem) {
                                navItem.classList.remove("selected");
                            });
                        this.classList.add("selected");
                        document
                            .querySelectorAll(".sidebarmenu nav")
                            .forEach(function (nav) {
                                nav.classList.remove("d-block");
                            });
                        document
                            .getElementById("menu-right-" + id)
                            .classList.add("d-block");
                        document.body.setAttribute("data-sidebartype", "full");
                    });
                });
        }
    });
}

if ((at = "horizontal")) {
    function findMatchingElement() {
        var currentUrl = window.location.pathname;
        var anchors = document.querySelectorAll("#sidebarnavh ul#sidebarnav a");
        for (var i = 0; i < anchors.length; i++) {
            if (anchors[i].pathname.toLowerCase() == currentUrl.toLowerCase()) {
                return anchors[i];
            }
        }

        return null; // Return null if no matching element is found
    }

    var elements = findMatchingElement();

    if (elements) {
        elements.classList.add("active");
    }
    document
        .querySelectorAll("#sidebarnavh ul#sidebarnav a.active")
        .forEach(function (link) {
            link.closest("a").parentElement.classList.add("selected");
            link.closest("ul").parentElement.classList.add("selected");
        });
}