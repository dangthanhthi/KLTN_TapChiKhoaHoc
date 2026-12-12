import { mkdir, rename, rm, lstat, writeFile } from 'node:fs/promises';
import { join } from 'node:path';
import { projectRoot, copyPublicWeb, requireWorkspaceChild } from './web-assets.mjs';

// Exclusively owned by this builder. Never clean the shared dist directory.
const output = requireWorkspaceChild(join(projectRoot, 'dist/web'));
const stage = requireWorkspaceChild(join(projectRoot, 'dist', `web-build-${process.pid}-${Date.now()}`));
const parent = await lstat(join(projectRoot, 'dist')).catch(error => { if (error.code !== 'ENOENT') throw error; return null; });
if (parent?.isSymbolicLink()) throw new Error('dist must not be a symlink or junction');
await mkdir(stage, { recursive: true });
try {
  const manifest = await copyPublicWeb(stage);
  const current = await lstat(output).catch(error => { if (error.code !== 'ENOENT') throw error; return null; });
  if (current?.isSymbolicLink() || (current && !current.isDirectory())) throw new Error('Unsafe Web output path');
  if (current) await rm(output, { recursive: true });
  await rename(stage, output);
  await writeFile(join(projectRoot, 'dist/web-manifest.json'), JSON.stringify(manifest, null, 2));
  console.log(JSON.stringify({ output, files: manifest.length, bytes: manifest.reduce((sum, file) => sum + file.bytes, 0) }));
} finally {
  await rm(stage, { recursive: true, force: true });
}
