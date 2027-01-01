import { dotnet } from './_framework/dotnet.js';

const canvas = document.getElementById('canvas');
canvas.addEventListener('contextmenu', (e) => e.preventDefault());

const { getAssemblyExports, getConfig, runMain } = await dotnet
    .withModuleConfig({ canvas })
    .create();

const config = getConfig();
const exports = await getAssemblyExports(config.mainAssemblyName);

await runMain(config.mainAssemblyName, []);

const updateFrame = exports.tinycube.WebAssembly.WasmProgram.UpdateFrame;
function loop() {
    updateFrame();
    requestAnimationFrame(loop);
}
requestAnimationFrame(loop);
