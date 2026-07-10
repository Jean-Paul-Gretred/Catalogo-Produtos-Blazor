(function () {
    let handler = null;

    function click(sel) {
        const el = document.querySelector(sel);
        if (el && !el.disabled) el.click();
    }

    window.galleryKeys = {
        bind: function () {
            if (handler) return;
            handler = function (e) {
                // Fecha com Esc (prioriza botão X mais próximo)
                if (e.key === 'Escape') {
                    click('.gm-dialog .gm-close');
                }
                // Navegação
                if (e.key === 'ArrowLeft') {
                    click('.gm-dialog .gm-prev');
                }
                if (e.key === 'ArrowRight') {
                    click('.gm-dialog .gm-next');
                }
            };
            window.addEventListener('keydown', handler);
        },
        unbind: function () {
            if (!handler) return;
            window.removeEventListener('keydown', handler);
            handler = null;
        }
    };
})();
