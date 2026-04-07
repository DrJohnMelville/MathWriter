window.MathWriter = {
    renderLatex: function (elementId, latex, displayMode) {
        const el = document.getElementById(elementId);
        if (!el) return;
        try {
            katex.render(latex, el, {
                displayMode: displayMode,
                throwOnError: false,
                errorColor: '#cc0000'
            });
        } catch (e) {
            el.textContent = e.message;
            el.style.color = '#cc0000';
        }
    }
};
