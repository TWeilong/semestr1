(() => {
    const modal = document.querySelector("#card-modal");
    const closeButton = document.querySelector("#card-modal-close");
    const title = document.querySelector("#card-modal-title");
    const subtitle = document.querySelector("#card-modal-subtitle");
    const rules = document.querySelector("#card-modal-rules");
    const image = document.querySelector("#card-modal-image");
    const category = document.querySelector("#card-modal-category");
    const setName = document.querySelector("#card-modal-set");
    const properties = document.querySelector("#card-modal-properties");
    let previouslyFocused = null;

    function showValue(value) {
        if (value === null || value === undefined || value === "") {
            return "—";
        }

        return String(value);
    }

    function addProperty(label, value, wide = false) {
        const item = document.createElement("div");
        const term = document.createElement("dt");
        const description = document.createElement("dd");

        item.className = wide
            ? "card-modal__property card-modal__property--wide"
            : "card-modal__property";
        term.textContent = label;
        description.textContent = showValue(value);
        item.append(term, description);
        properties.append(item);
    }

    function openCard(event) {
        const { card, imageSrc } = event.detail || {};
        if (!card) return;

        previouslyFocused = document.activeElement;
        title.textContent = showValue(card.Name);
        subtitle.textContent = card.Subtitle || "";
        subtitle.hidden = !card.Subtitle;
        rules.textContent = card.RulesText || "";
        rules.hidden = !card.RulesText;
        image.src = imageSrc || "";
        image.alt = `${showValue(card.Name)} card`;
        category.textContent = showValue(card.SetCategory);
        setName.textContent = showValue(card.SetName);

        properties.replaceChildren();
        addProperty("Type(s)", card.Type);
        addProperty("Keyword(s)", card.Keyword);
        addProperty("Aspect(s)", card.Aspect);
        addProperty("Trait(s)", card.Trait);
        addProperty("Arena", card.Arena);
        addProperty("Rarity", card.Rarity);
        addProperty("Cost", card.Cost);
        addProperty("Power", card.Power);
        addProperty("HP", card.HP);
        addProperty("Upgrade Power", card.UpgradePower == null ? null : `+${card.UpgradePower}`);
        addProperty("Upgrade HP", card.UpgradeHP == null ? null : `+${card.UpgradeHP}`);
        addProperty("Set", card.SetName);
        addProperty("Artist", card.Artist);
        addProperty("Card Number", card.Number);

        modal.hidden = false;
        document.body.classList.add("modal-open");
        closeButton.focus();
    }

    function closeCard() {
        if (modal.hidden) return;

        modal.hidden = true;
        document.body.classList.remove("modal-open");
        image.removeAttribute("src");
        if (previouslyFocused instanceof HTMLElement) previouslyFocused.focus();
    }

    document.addEventListener("card-modal:open", openCard);
    closeButton.addEventListener("click", closeCard);
    modal.querySelector(".card-modal__scrim").addEventListener("click", closeCard);
    document.addEventListener("keydown", event => {
        if (event.key === "Escape") closeCard();
    });
})();
