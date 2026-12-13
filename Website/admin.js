(() => {
    const addSelect = document.querySelector("#available-card");
    const editSelect = document.querySelector("#edit-card-id");
    const hideSelect = document.querySelector("#visible-card");
    const editForm = document.querySelector("#edit-card-form");
    let cards = [];

    function optionLabel(card) {
        return `${card.Number} — ${card.Name}`;
    }

    function fillSelect(select, items, placeholder) {
        select.replaceChildren(new Option(placeholder, ""));
        for (const card of items) {
            select.add(new Option(optionLabel(card), String(card.Id)));
        }
    }

    function setEditFields(card) {
        for (const [fieldName, propertyName] of Object.entries({
            number: "Number",
            name: "Name",
            type: "Type",
            cost: "Cost",
            hp: "HP",
            power: "Power",
            upgrade_hp: "UpgradeHP",
            upgrade_power: "UpgradePower",
            arena: "Arena",
            trait: "Trait",
            keyword: "Keyword",
            rarity: "Rarity",
            set_name: "SetName",
            set_category: "SetCategory",
            aspect: "Aspect"
        })) {
            editForm.elements[fieldName].value = card[propertyName] ?? "";
        }
    }

    editSelect.addEventListener("change", () => {
        const selectedCard = cards.find(card => String(card.Id) === editSelect.value);
        if (selectedCard) setEditFields(selectedCard);
    });

    fetch("/api/admin/cards")
        .then(response => {
            if (!response.ok) throw new Error("Не удалось загрузить карточки из базы.");
            return response.json();
        })
        .then(data => {
            cards = data;
            fillSelect(addSelect, cards.filter(card => !card.IsVisible), "Выберите скрытую карточку");
            fillSelect(editSelect, cards, "Выберите карточку для редактирования");
            fillSelect(hideSelect, cards.filter(card => card.IsVisible), "Выберите карточку для скрытия");
        })
        .catch(() => {
            addSelect.replaceChildren(new Option("Не удалось загрузить список", ""));
            editSelect.replaceChildren(new Option("Не удалось загрузить список", ""));
            hideSelect.replaceChildren(new Option("Не удалось загрузить список", ""));
        });
})();
