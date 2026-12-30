// Turns the first card once when it comes into view, so people see that the cards can turn
export function peek(cards) {
    const stop = () => cards.classList.remove("peek");

    const observer = new IntersectionObserver(entries => {
        if (entries.some(entry => entry.isIntersecting)) {
            observer.disconnect();
            cards.classList.add("peek");
        }
    }, { threshold: 0.5 });

    cards.addEventListener("pointerover", stop);
    cards.addEventListener("click", stop);
    cards.firstElementChild.addEventListener("animationend", stop);
    observer.observe(cards);
}
