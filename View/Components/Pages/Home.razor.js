// Positions in the portfolio chart's SVG coordinate system.
const curve = [
    [0, 165.014], [28.119, 145.775], [56.238, 155.395], [84.357, 125.056],
    [112.476, 133.195], [140.595, 108.776], [168.714, 118.396], [196.833, 80.657],
    [224.952, 99.157], [253.071, 114.696], [281.190, 71.038], [309.309, 82.877],
    [337.428, 54.018], [365.547, 63.638], [393.666, 85.837], [421.785, 40.699],
    [449.904, 52.538], [478.023, 24.419], [506.142, 41.439], [534.261, 11.100], [572, 18.499]
];
const playbackInterval = 1800;
const resumeDelay = 4000;
const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");

function supportsHover(event) {
    return event.pointerType === "mouse" || event.pointerType === "pen";
}

function bindPortfolio(portfolio, signal) {
    const plot = portfolio.querySelector("[data-chart-plot]");
    const marker = plot.querySelector("[data-chart-marker]");
    const guide = marker.querySelector("line");
    const dayLabel = portfolio.querySelector("[data-balance-day]");
    const balance = portfolio.querySelector("[data-balance]");
    const change = portfolio.querySelector("[data-balance-change]");
    const cash = portfolio.querySelector("[data-chart-cash-value]");
    const invested = portfolio.querySelector("[data-chart-invested-value]");
    const announcement = portfolio.querySelector("[data-chart-announcement]");
    const buttons = [...portfolio.querySelectorAll("[data-chart-day]")];
    const dates = buttons.map(button => button.dataset);
    const anchors = dates.map(date => Number(date.chartX));
    const { width: chartWidth, height: chartHeight } = plot.viewBox.baseVal;
    let selected = buttons.findIndex(button => button.getAttribute("aria-pressed") === "true");
    let markerX = anchors[selected];
    let markerFrame;
    let playbackTimer;
    let lastInteraction = -Infinity;

    function paintMarker(x) {
        markerX = x;
        const nextIndex = curve.findIndex(point => point[0] >= x);
        const right = Math.max(1, nextIndex === -1 ? curve.length - 1 : nextIndex);
        const [leftX, leftY] = curve[right - 1];
        const [rightX, rightY] = curve[right];
        const y = leftY + (rightY - leftY) * (x - leftX) / (rightX - leftX);
        marker.setAttribute("transform", "translate(" + x + " " + y + ")");
        guide.setAttribute("y1", -y);
        guide.setAttribute("y2", chartHeight - y);
    }

    function moveMarker(target, duration) {
        cancelAnimationFrame(markerFrame);
        if (!duration || reducedMotion.matches || markerX === target) {
            paintMarker(target);
            return;
        }

        const startX = markerX;
        const startedAt = performance.now();
        function animate(now) {
            const progress = Math.min((now - startedAt) / duration, 1);
            const eased = 1 - (1 - progress) ** 3;
            paintMarker(startX + (target - startX) * eased);
            if (progress < 1) {
                markerFrame = requestAnimationFrame(animate);
            }
        }

        markerFrame = requestAnimationFrame(animate);
    }

    function showDate(index, duration) {
        if (index === selected) {
            return;
        }

        buttons[selected].setAttribute("aria-pressed", "false");
        buttons[index].setAttribute("aria-pressed", "true");
        selected = index;
        const date = dates[index];
        dayLabel.textContent = "Your total money · Day " + date.chartDay;
        balance.textContent = date.chartBalance;
        change.textContent = date.chartChange;
        cash.textContent = date.chartCash;
        invested.textContent = date.chartInvested;
        moveMarker(anchors[index], duration);
    }

    function schedule(delay) {
        clearTimeout(playbackTimer);
        if (document.hidden || reducedMotion.matches) {
            return;
        }

        playbackTimer = setTimeout(() => {
            showDate((selected + 1) % dates.length, 340);
            schedule(playbackInterval);
        }, delay);
    }

    function holdAfterUse() {
        lastInteraction = performance.now();
        schedule(resumeDelay);
    }

    function scrub(event) {
        const bounds = plot.getBoundingClientRect();
        if (!bounds.width) {
            return;
        }

        const x = (event.clientX - bounds.left) / bounds.width * chartWidth;
        const closest = anchors.reduce((index, anchor, candidate) =>
            Math.abs(x - anchor) < Math.abs(x - anchors[index]) ? candidate : index, 0);

        showDate(closest, 140);
        holdAfterUse();
    }

    function hoverScrub(event) {
        if (supportsHover(event)) {
            scrub(event);
        }
    }

    buttons.forEach((button, index) => {
        button.addEventListener("click", () => {
            showDate(index, 140);
            holdAfterUse();
            const date = dates[index];
            announcement.textContent = "Day " + date.chartDay + ". Total balance " + date.chartBalance + ".";
        }, { signal });
    });
    plot.addEventListener("pointerenter", hoverScrub, { signal });
    plot.addEventListener("pointermove", hoverScrub, { signal });
    plot.addEventListener("click", scrub, { signal });
    portfolio.addEventListener("pointerleave", event => {
        if (supportsHover(event) && performance.now() - lastInteraction < resumeDelay) {
            holdAfterUse();
        }
    }, { signal });
    document.addEventListener("visibilitychange", () => schedule(resumeDelay), { signal });
    reducedMotion.addEventListener("change", () => {
        if (reducedMotion.matches) {
            moveMarker(anchors[selected], 0);
        }
        schedule(resumeDelay);
    }, { signal });
    signal.addEventListener("abort", () => {
        clearTimeout(playbackTimer);
        cancelAnimationFrame(markerFrame);
    }, { once: true });
    schedule(playbackInterval);
}

function bindCard(card, signal) {
    const face = card.querySelector(".practice-face");
    let lastPointer;
    let frame = 0;

    function draw() {
        frame = 0;
        const { left, top } = card.getBoundingClientRect();
        const { clientWidth: width, clientHeight: height } = face;
        if (!width || !height) {
            return;
        }

        const localX = lastPointer.x - left - face.offsetLeft - face.clientLeft;
        const localY = lastPointer.y - top - face.offsetTop - face.clientTop;
        const x = Math.max(0, Math.min(width, localX));
        const y = Math.max(0, Math.min(height, localY));
        card.style.setProperty("--glow-x", x + "px");
        card.style.setProperty("--glow-y", y + "px");
        card.style.setProperty("--tilt-x", (0.5 - y / height) * 6.5 + "deg");
        card.style.setProperty("--tilt-y", (x / width - 0.5) * 9 + "deg");
        card.style.setProperty("--depth", "-2px");
        card.dataset.pointing = "";
    }

    function track(event) {
        if (!supportsHover(event)) {
            return;
        }

        lastPointer = { x: event.clientX, y: event.clientY };
        if (!frame) {
            frame = requestAnimationFrame(draw);
        }
    }

    function reset() {
        cancelAnimationFrame(frame);
        frame = 0;
        delete card.dataset.pointing;
        card.style.removeProperty("--tilt-x");
        card.style.removeProperty("--tilt-y");
        card.style.removeProperty("--depth");
    }

    card.addEventListener("pointerenter", track, { signal });
    card.addEventListener("pointermove", track, { signal });
    card.addEventListener("pointerleave", reset, { signal });
    card.addEventListener("pointercancel", reset, { signal });
    signal.addEventListener("abort", reset, { once: true });
}

class TradeArenaLanding extends HTMLElement {
    connectedCallback() {
        this.events = new AbortController();
        const { signal } = this.events;
        requestAnimationFrame(() => {
            if (!signal.aborted) {
                bindPortfolio(this.querySelector("[data-portfolio]"), signal);
                this.querySelectorAll("[data-practice-card]").forEach(card => bindCard(card, signal));
            }
        });
    }

    disconnectedCallback() {
        this.events.abort();
    }
}

if (!customElements.get("trade-arena-landing")) {
    customElements.define("trade-arena-landing", TradeArenaLanding);
}