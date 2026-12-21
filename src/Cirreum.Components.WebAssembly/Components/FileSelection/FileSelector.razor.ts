export function clearInput(fileInputId: string): void {
	const fileInput = document.getElementById(fileInputId);
	if (fileInput instanceof HTMLInputElement) {
		fileInput.value = "";
	}
}

const fileInputAbortControllers = new Map<string, AbortController>();
export function attachClickHandler(buttonId: string, fileInputId: string): void {
	const button = document.getElementById(buttonId);
	const fileInput = document.getElementById(fileInputId);

	if (!(button instanceof HTMLElement) || !(fileInput instanceof HTMLInputElement)) {
		return;
	}

	// Clean up existing handler if any
	fileInputAbortControllers.get(buttonId)?.abort();

	const controller = new AbortController();
	button.addEventListener("click", () => fileInput.click(), { signal: controller.signal });
	fileInputAbortControllers.set(buttonId, controller);
}
export function detachClickHandler(buttonId: string): void {
	fileInputAbortControllers.get(buttonId)?.abort();
	fileInputAbortControllers.delete(buttonId);
}

const dropAbortControllers = new Map<string, AbortController>();

// Takes files dropped on an element and gives them to the file input, so they go through the same checks as picked
// files. Only drags that carry files are taken; text dragged into a text box still reaches it.
export function attachDropHandler(targetId: string, fileInputId: string): void {
	const target = document.getElementById(targetId);
	const fileInput = document.getElementById(fileInputId);
	if (!(target instanceof HTMLElement) || !(fileInput instanceof HTMLInputElement)) {
		return;
	}

	dropAbortControllers.get(targetId)?.abort();
	const controller = new AbortController();
	const { signal } = controller;

	const carriesFiles = (e: DragEvent) => Array.from(e.dataTransfer?.types ?? []).includes("Files");

	const over = (e: DragEvent) => {
		if (!carriesFiles(e) || fileInput.disabled) {
			return;
		}
		e.preventDefault(); // otherwise the browser refuses the drop and opens the file
		target.toggleAttribute("drop-files", true);
	};

	target.addEventListener("dragenter", over, { signal });
	target.addEventListener("dragover", over, { signal });
	target.addEventListener("dragleave", (e: DragEvent) => {
		// Moving between the element's own children raises this too. The next dragover puts the mark back if the
		// browser does not say where the pointer went.
		if (!(e.relatedTarget instanceof Node && target.contains(e.relatedTarget))) {
			target.removeAttribute("drop-files");
		}
	}, { signal });
	target.addEventListener("drop", (e: DragEvent) => {
		target.removeAttribute("drop-files");
		if (!carriesFiles(e) || fileInput.disabled || !e.dataTransfer) {
			return;
		}
		e.preventDefault();
		fileInput.files = e.dataTransfer.files;
		fileInput.dispatchEvent(new Event("change", { bubbles: true }));
	}, { signal });

	dropAbortControllers.set(targetId, controller);
}

export function detachDropHandler(targetId: string): void {
	dropAbortControllers.get(targetId)?.abort();
	dropAbortControllers.delete(targetId);
	document.getElementById(targetId)?.removeAttribute("drop-files");
}

const pasteAbortControllers = new Map<string, AbortController>();

// Takes files pasted into an element and gives them to the file input, so they go through the same checks as picked
// files. A paste that carries text is left to the element: an office application puts a picture of the copied text on
// the clipboard as well.
export function attachPasteHandler(targetId: string, fileInputId: string): void {
	const target = document.getElementById(targetId);
	const fileInput = document.getElementById(fileInputId);
	if (!(target instanceof HTMLElement) || !(fileInput instanceof HTMLInputElement)) {
		return;
	}

	pasteAbortControllers.get(targetId)?.abort();
	const controller = new AbortController();

	target.addEventListener("paste", (e: ClipboardEvent) => {
		const data = e.clipboardData;
		if (!data || data.files.length === 0 || data.types.includes("text/plain") || fileInput.disabled) {
			return;
		}
		e.preventDefault();
		fileInput.files = data.files;
		fileInput.dispatchEvent(new Event("change", { bubbles: true }));
	}, { signal: controller.signal });

	pasteAbortControllers.set(targetId, controller);
}

export function detachPasteHandler(targetId: string): void {
	pasteAbortControllers.get(targetId)?.abort();
	pasteAbortControllers.delete(targetId);
}
