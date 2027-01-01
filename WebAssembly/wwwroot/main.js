import { dotnet } from './_framework/dotnet.js'

const canvas = document.getElementById('canvas');
const status = document.getElementById('status');
canvas.addEventListener('contextmenu', e => e.preventDefault()); // right click places blocks

try {
    const { getAssemblyExports, getConfig, runMain, Module } = await dotnet.create();
    Module.canvas = canvas; // raylib draws here
    await runMain();
    const game = (await getAssemblyExports(getConfig().mainAssemblyName)).tinycube.WebAssembly.WasmProgram;
    window.dispatchEvent(new Event('resize')); // raylib makes the canvas as big as the page only when it changes
    canvas.focus();
    status.hidden = true;

    // The browser decides when to draw, a normal game loop would freeze the page
    const frame = () => {
        try {
            game.UpdateFrame();
            requestAnimationFrame(frame);
        } catch (e) { fail(e); }
    };
    requestAnimationFrame(frame);
} catch (e) { fail(e); }

function fail(e) {
    console.error(e);
    status.textContent = 'The game crashed, details are in the browser console (F12)';
    status.hidden = false;
}
