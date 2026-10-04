console.log("textHighlight.js загружен");

let highlightButton = null;
let currentRange = null;

function getTextIndex(container, targetNode, targetOffset) {
    const range = document.createRange();
    range.selectNodeContents(container);
    range.setEnd(targetNode, targetOffset);

    // Текст от начала контейнера до нужной позиции
    const textBefore = range.toString();

    // Учитываем только текст без начальных пробелов и переносов
    const normalizedBefore = textBefore.replace(/^\s+/, "");

    return normalizedBefore.length;
}

function initTextHighlight(dotNetRef) {
    console.log("[Highlight] Инициализация");

    document.addEventListener("mouseup", function () {
        const selection = window.getSelection();

        if (!selection || selection.isCollapsed || !selection.toString().trim()) {
            return;
        }

        currentRange = selection.getRangeAt(0).cloneRange();

        if (!highlightButton) {
            highlightButton = document.createElement("button");
            highlightButton.textContent = "Выделить";
            highlightButton.style.position = "fixed";
            highlightButton.style.zIndex = "9999";
            highlightButton.style.padding = "6px 12px";

            document.body.appendChild(highlightButton);

            highlightButton.addEventListener("mousedown", function (e) {
                e.preventDefault();
            });

            highlightButton.addEventListener("click", async function () {
                if (!currentRange) return;

                try {
                    const savedRange = currentRange.cloneRange();

                    const startNode =
                        savedRange.startContainer.nodeType === Node.TEXT_NODE
                            ? savedRange.startContainer.parentElement
                            : savedRange.startContainer;

                    const container = startNode?.closest(".text-block");

                    if (!container) {
                        console.error("[Ошибка] .text-block не найден");
                        return;
                    }

                    const postId = container.getAttribute("data-post-id");
                    const userId = container.getAttribute("data-post-userId");

                    const fullText = container.textContent ?? "";
                    const selectedText = savedRange.toString();

                    // Убираем только пробелы и переносы в начале контейнера
                    const leadingWhitespace = fullText.match(/^\s*/)?.[0] ?? "";
                    const textWithoutLeadingWhitespace = fullText.slice(
                        leadingWhitespace.length
                    );

                    const rawStartIndex = getTextIndex(
                        container,
                        savedRange.startContainer,
                        savedRange.startOffset
                    );

                    const rawEndIndex = getTextIndex(
                        container,
                        savedRange.endContainer,
                        savedRange.endOffset
                    );

                    const startIndex = rawStartIndex;
                    const endIndex = rawEndIndex;
                    const length = endIndex - startIndex;

                    console.log("========== ДАННЫЕ ВЫДЕЛЕНИЯ ==========");
                    console.log("PostId:", postId);
                    console.log("Исходный текст:", JSON.stringify(fullText));
                    console.log("Текст без начальных пробелов:", JSON.stringify(textWithoutLeadingWhitespace));
                    console.log("Начальные пробелы:", JSON.stringify(leadingWhitespace));
                    console.log("Выделено:", JSON.stringify(selectedText));
                    console.log("StartIndex:", startIndex);
                    console.log("EndIndex:", endIndex);
                    console.log("Length:", length);

                    console.log(
                        "Текст по индексам:",
                        JSON.stringify(
                            textWithoutLeadingWhitespace.substring(startIndex, endIndex)
                        )
                    );

                    if (
                        !postId ||
                        startIndex < 0 ||
                        endIndex < startIndex ||
                        endIndex > textWithoutLeadingWhitespace.length ||
                        length <= 0
                    ) {
                        console.error("[Ошибка] Индексы вне границ текста");
                        return;
                    }

                    console.log("[Blazor] Отправляем:", {
                        postId,
                        startIndex,
                        length
                    });

                    await dotNetRef.invokeMethodAsync(
                        "TextHighlighted",
                        postId,
                    

                        startIndex,
                        length,
                            userId
                    );

                    console.log("[Blazor] Успешно");
                } catch (error) {
                    console.error("[Blazor] Ошибка:", error);
                } finally {
                    highlightButton.style.display = "none";
                    currentRange = null;
                }
            });
        }

        const rect = currentRange.getBoundingClientRect();

        highlightButton.style.left =
            `${rect.left + rect.width / 2 - highlightButton.offsetWidth / 2}px`;

        highlightButton.style.top =
            `${Math.max(0, rect.top - highlightButton.offsetHeight - 8)}px`;

        highlightButton.style.display = "block";
    });
}