import { mkdir, writeFile } from 'node:fs/promises';
import { join, resolve } from 'node:path';
import { copyPublicWeb } from './web-assets.mjs';

const root = resolve(import.meta.dirname, '..');
const localDate = new Intl.DateTimeFormat('en-CA', { timeZone: 'Asia/Ho_Chi_Minh' }).format(new Date()).replaceAll('-', '');
const reportRoot = resolve(root, process.argv[2] || `output/deploy-${localDate}`);
const stamp = new Date().toISOString().replace(/[^0-9]/g, '').slice(0, 14);
const stage = join(root, 'dist', `vercel-static-${stamp}`);
const staticRoot = join(stage, '.vercel', 'output', 'static');
await mkdir(staticRoot, { recursive: true });
const manifest = await copyPublicWeb(staticRoot);
const config = {
  version: 3,
  routes: [
    { src: '^/api/(.*)$', dest: 'https://huit-journal-api.runasp.net/api/$1' },
    { src: '^/uploads/avatars/(.*)$', dest: 'https://huit-journal-api.runasp.net/uploads/avatars/$1' },
    { src: '^/$', dest: '/index.html' },
    { handle: 'filesystem' }
  ]
};
await writeFile(join(stage, '.vercel', 'output', 'config.json'), JSON.stringify(config, null, 2));
// The stage contains only public Web assets, never the shared dist/API folders.
await writeFile(join(stage, 'manifest.json'), JSON.stringify(manifest, null, 2));
await mkdir(reportRoot, { recursive: true });
await writeFile(join(reportRoot, 'vercel-stage-path.txt'), stage);
console.log(JSON.stringify({ stage, files: manifest.length, bytes: manifest.reduce((n, f) => n + f.bytes, 0) }));
