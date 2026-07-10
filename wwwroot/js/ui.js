window.ui = (function () {
    let _scrollY = 0;
    let _locked = false;

    function lockBody() {
        if (_locked) return;

        _scrollY = window.scrollY || document.documentElement.scrollTop || 0;
        _locked = true;

        document.body.style.position = "fixed";
        document.body.style.top = `-${_scrollY}px`;
        document.body.style.left = "0";
        document.body.style.right = "0";
        document.body.style.width = "100%";
        document.body.style.overflow = "hidden";
    }

    function unlockBody() {
        if (!_locked) return;

        document.body.style.position = "";
        document.body.style.top = "";
        document.body.style.left = "";
        document.body.style.right = "";
        document.body.style.width = "";
        document.body.style.overflow = "";

        window.scrollTo(0, _scrollY);
        _locked = false;
    }

    return {
        setScrollLock: function (locked) {
            if (locked) lockBody();
            else unlockBody();
        },
        getScrollY: function () {
            return window.scrollY || document.documentElement.scrollTop || 0;
        },
        restoreScrollY: function (scrollY) {
            requestAnimationFrame(function () {
                window.scrollTo(0, scrollY || 0);
            });
        },
        scrollToSelectorTop: function (selector) {
            requestAnimationFrame(function () {
                const el = document.querySelector(selector);
                if (!el) return;

                const header = document.querySelector(".site-header");
                const headerHeight = header ? header.getBoundingClientRect().height : 0;
                const top = el.getBoundingClientRect().top + window.scrollY - headerHeight - 8;
                window.scrollTo({ top: Math.max(0, top), behavior: "auto" });
            });
        }
    };
})();
