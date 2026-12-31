(function () {
    "use strict";

    const KeyCodes = {
        Backspace: 8,
        Tab: 9,
        Enter: 13,
        NumpadEnter: 13,
        ShiftLeft: 160,
        ShiftRight: 161,
        ControlLeft: 162,
        ControlRight: 163,
        AltLeft: 164,
        AltRight: 165,
        MetaLeft: 91,
        MetaRight: 92,
        Pause: 19,
        CapsLock: 20,
        Escape: 27,
        Space: 32,
        PageUp: 33,
        PageDown: 34,
        End: 35,
        Home: 36,
        ArrowLeft: 37,
        ArrowUp: 38,
        ArrowRight: 39,
        ArrowDown: 40,
        PrintScreen: 44,
        Insert: 45,
        Delete: 46,
        ContextMenu: 93,
        NumpadMultiply: 106,
        NumpadAdd: 107,
        NumpadSubtract: 109,
        NumpadDecimal: 110,
        NumpadDivide: 111,
        NumLock: 144,
        ScrollLock: 145,
        Semicolon: 186,
        Equal: 187,
        Comma: 188,
        Minus: 189,
        Period: 190,
        Slash: 191,
        Backquote: 192,
        BracketLeft: 219,
        Backslash: 220,
        BracketRight: 221,
        Quote: 222
    };

    for (let i = 0; i <= 9; i++) {
        KeyCodes["Digit" + i] = 48 + i;
        KeyCodes["Numpad" + i] = 96 + i;
    }
    for (let i = 0; i < 26; i++) {
        KeyCodes["Key" + String.fromCharCode(65 + i)] = 65 + i;
    }
    for (let i = 1; i <= 24; i++) {
        KeyCodes["F" + i] = 111 + i;
    }

    function isInteractiveTarget(target) {
        return target instanceof Element && target.closest(
            "input, textarea, select, button, a, summary, dialog, [contenteditable=''], [contenteditable='true']") != null;
    }

    function installBrowserInput() {
        const canvas = document.getElementById("canvas");
        if (!(canvas instanceof HTMLCanvasElement)) {
            return;
        }

        const state = {
            hasPointer: false,
            x: 0,
            y: 0,
            buttons: 0,
            wheelX: 0,
            wheelY: 0,
            keys: new Set(),
            heldKeys: new Set(),
            latchedKeys: new Set(),
            latchedButtons: 0,
            touches: [],
            dirty: true
        };
        const activeTouches = new Map();
        let primaryTouchId = null;

        function markDirty() {
            state.dirty = true;
        }

        function toCanvasPoint(clientX, clientY) {
            const rect = canvas.getBoundingClientRect();
            const width = Math.max(1, canvas.width);
            const height = Math.max(1, canvas.height);
            const scaleX = rect.width > 0 ? width / rect.width : 1;
            const scaleY = rect.height > 0 ? height / rect.height : 1;
            const x = Math.min(Math.max(Math.round((clientX - rect.left) * scaleX), 0), width - 1);
            const y = Math.min(Math.max(Math.round((clientY - rect.top) * scaleY), 0), height - 1);
            return { x, y };
        }

        function setPointer(point, buttons, hasPointer) {
            if (state.x === point.x &&
                state.y === point.y &&
                state.buttons === buttons &&
                state.hasPointer === hasPointer) {
                return;
            }

            state.x = point.x;
            state.y = point.y;
            state.buttons = buttons;
            state.latchedButtons |= buttons;
            state.hasPointer = hasPointer;
            markDirty();
        }

        function setButtons(buttons) {
            state.latchedButtons |= buttons;
            if (state.buttons === buttons) {
                return;
            }

            state.buttons = buttons;
            markDirty();
        }

        function activateAudio() {
            globalThis.MonoGameWebHost?.getActiveHost?.()?.audio?.requestAudioActivation?.();
        }

        function releaseTouches() {
            for (const [id, point] of activeTouches) {
                state.touches.push({ id, x: point.x, y: point.y, phase: 2 });
            }
            activeTouches.clear();
            primaryTouchId = null;
            markDirty();
        }

        function resetInput() {
            state.heldKeys.clear();
            state.keys.clear();
            state.latchedKeys.clear();
            state.latchedButtons = 0;
            setButtons(0);
            state.latchedButtons = 0;
            releaseTouches();
        }

        function handleMouseMove(e) {
            if (e.target === canvas && isInteractiveTarget(e.target) === false) {
                setPointer(toCanvasPoint(e.clientX, e.clientY), e.buttons, true);
                e.stopImmediatePropagation();
                return;
            }

            if (state.buttons !== 0) {
                setButtons(e.buttons);
            }
        }

        function handleMouseDown(e) {
            if (e.target !== canvas) {
                return;
            }

            setPointer(toCanvasPoint(e.clientX, e.clientY), e.buttons, true);
            e.stopImmediatePropagation();
            if (e.button === 1 || e.button >= 3) {
                e.preventDefault();
            }
        }

        function handleMouseUp(e) {
            const onCanvas = e.target === canvas;
            if (onCanvas) {
                setPointer(toCanvasPoint(e.clientX, e.clientY), e.buttons, true);
            }
            if (!onCanvas && state.buttons === 0 && e.buttons === 0) {
                return;
            }

            setButtons(e.buttons);
            e.stopImmediatePropagation();
            if (e.button === 1 || e.button >= 3) {
                e.preventDefault();
            }
        }

        function handleMouseEnter(e) {
            setPointer(toCanvasPoint(e.clientX, e.clientY), e.buttons, true);
            e.stopImmediatePropagation();
        }

        function handleMouseLeave(e) {
            if (state.hasPointer) {
                state.hasPointer = false;
                markDirty();
            }
            e.stopImmediatePropagation();
        }

        function normalizeWheelDelta(value, deltaMode) {
            switch (deltaMode) {
                case 1:
                    return value / 3;
                case 2:
                    return value * 80;
                default:
                    return value / 100;
            }
        }

        function handleWheel(e) {
            if (e.target !== canvas) {
                return;
            }

            const deltaX = normalizeWheelDelta(e.deltaX, e.deltaMode);
            const deltaY = normalizeWheelDelta(e.deltaY, e.deltaMode);
            state.wheelX += Math.round(deltaX * 120);
            state.wheelY += Math.round(-deltaY * 120);
            markDirty();
            e.preventDefault();
            e.stopImmediatePropagation();
        }

        function handleTouch(e, phase) {
            if (e.target !== canvas) {
                return;
            }

            e.preventDefault();
            e.stopImmediatePropagation();
            activateAudio();

            for (let i = 0; i < e.changedTouches.length; i++) {
                const touch = e.changedTouches[i];
                const point = toCanvasPoint(touch.clientX, touch.clientY);
                state.touches.push({ id: touch.identifier, x: point.x, y: point.y, phase });

                if (phase === 2) {
                    activeTouches.delete(touch.identifier);
                }
                else {
                    activeTouches.set(touch.identifier, point);
                }

                if (phase === 0 && primaryTouchId === null) {
                    primaryTouchId = touch.identifier;
                }
                if (touch.identifier === primaryTouchId) {
                    if (phase === 2) {
                        primaryTouchId = activeTouches.keys().next().value ?? null;
                    }
                    const primary = primaryTouchId !== null ? activeTouches.get(primaryTouchId) : null;
                    setPointer(primary ?? point, primary ? 1 : 0, primary != null);
                }
            }

            markDirty();
        }

        function handleKeyEvent(e, isDown) {
            if (e.isComposing || isInteractiveTarget(e.target)) {
                return;
            }

            const code = KeyCodes[e.code];
            if (code === undefined) {
                return;
            }

            e.stopImmediatePropagation();
            if (!e.ctrlKey && !e.metaKey && !e.altKey) {
                e.preventDefault();
            }

            if (isDown) {
                if (!state.heldKeys.has(e.code)) {
                    state.heldKeys.add(e.code);
                    if (!state.keys.has(code)) {
                        state.keys.add(code);
                        state.latchedKeys.add(code);
                        markDirty();
                    }
                }
                activateAudio();
            }
            else if (state.heldKeys.delete(e.code)) {
                let stillHeld = false;
                for (const heldCode of state.heldKeys) {
                    if (KeyCodes[heldCode] === code) {
                        stillHeld = true;
                        break;
                    }
                }
                if (!stillHeld && state.keys.delete(code)) {
                    markDirty();
                }
            }
        }

        window.addEventListener("mousemove", handleMouseMove, true);
        window.addEventListener("mousedown", handleMouseDown, true);
        window.addEventListener("mouseup", handleMouseUp, true);
        window.addEventListener("wheel", handleWheel, { capture: true, passive: false });
        window.addEventListener("keydown", e => handleKeyEvent(e, true), true);
        window.addEventListener("keyup", e => handleKeyEvent(e, false), true);
        window.addEventListener("keypress", e => {
            if (!e.isComposing && !isInteractiveTarget(e.target)) {
                e.stopImmediatePropagation();
            }
        }, true);
        window.addEventListener("contextmenu", e => {
            if (e.target === canvas) {
                e.preventDefault();
                e.stopImmediatePropagation();
            }
        }, true);
        window.addEventListener("blur", resetInput);
        document.addEventListener("visibilitychange", () => {
            if (document.hidden) {
                resetInput();
            }
        });

        canvas.addEventListener("mouseenter", handleMouseEnter, true);
        canvas.addEventListener("mouseleave", handleMouseLeave, true);
        canvas.addEventListener("touchstart", e => handleTouch(e, 0), { capture: true, passive: false });
        canvas.addEventListener("touchmove", e => handleTouch(e, 1), { capture: true, passive: false });
        canvas.addEventListener("touchend", e => handleTouch(e, 2), { capture: true, passive: false });
        canvas.addEventListener("touchcancel", e => handleTouch(e, 2), { capture: true, passive: false });

        function consume() {
            if (!state.dirty) {
                return "";
            }

            const reportedKeys = new Set(state.keys);
            for (const key of state.latchedKeys) {
                reportedKeys.add(key);
            }
            let pendingRelease = Array.from(state.latchedKeys).some(key => !state.keys.has(key));
            state.latchedKeys.clear();

            const reportedButtons = state.buttons | state.latchedButtons;
            pendingRelease ||= (reportedButtons & ~state.buttons) !== 0;
            state.latchedButtons = 0;

            const keys = Array.from(reportedKeys).sort((a, b) => a - b).join(",");
            const touches = state.touches.map(t => `${t.id},${t.x},${t.y},${t.phase}`).join(";");
            const reportedHasPointer = state.hasPointer || reportedButtons !== 0;
            const result = [
                `${reportedHasPointer ? 1 : 0},${state.x},${state.y},${reportedButtons},${state.wheelX},${state.wheelY}`,
                keys,
                touches
            ].join("|");

            state.wheelX = 0;
            state.wheelY = 0;
            state.touches.length = 0;
            state.dirty = pendingRelease;
            return result;
        }

        globalThis.VovachkaWebInput = { consume };
    }

    if (document.getElementById("canvas")) {
        installBrowserInput();
    }
    else {
        document.addEventListener("DOMContentLoaded", installBrowserInput, { once: true });
    }
})();
