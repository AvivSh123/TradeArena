const revealAfter = 320;

class TradeArenaBackToTop extends HTMLElement {
    #events;

    #updateVisibility = () => {
        const link = this.querySelector(".back-to-top");

        if (link) {
            link.hidden = window.scrollY < revealAfter;
        }
    };

    connectedCallback() {
        this.#events = new AbortController();
        const { signal } = this.#events;

        window.addEventListener("scroll", this.#updateVisibility, { passive: true, signal });
        window.addEventListener("pageshow", this.#updateVisibility, { signal });
        this.#updateVisibility();
    }

    disconnectedCallback() {
        this.#events?.abort();
    }
}

if (!customElements.get("trade-arena-back-to-top")) {
    customElements.define("trade-arena-back-to-top", TradeArenaBackToTop);
}
