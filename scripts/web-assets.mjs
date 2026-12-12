import { copyFile, mkdir, readdir, readFile, lstat } from 'node:fs/promises';
import { createHash } from 'node:crypto';
import { join, resolve, relative, extname } from 'node:path';

export const projectRoot = resolve(import.meta.dirname, '..');
const publicAssetTypes = new Set(['.svg', '.png', '.jpg', '.jpeg', '.gif', '.webp', '.ico', '.avif', '.woff', '.woff2', '.ttf', '.otf', '.css']);
const hash = bytes => createHash('sha256').update(bytes).digest('hex');

// Only declared public resources enter a release; tests/uploads/source trees never do.
export async function copyPublicWeb(destination, source = join(projectRoot, 'Web')) {
  for (const folder of [source, join(source, 'assets'), join(source, 'templates')]) {
    const stat = await lstat(folder);
    if (stat.isSymbolicLink() || !stat.isDirectory()) throw new Error('Public source directory must not be a symlink: ' + folder);
  }
  const files = [];
  async function copy(name, expectedHash) {
    if (name.split('/').some(part => !part || part === '..' || part.startsWith('.')) || name.includes('\\'))
      throw new Error('Invalid public asset path: ' + name);
    const from = join(source, name), stat = await lstat(from);
    if (!stat.isFile() || stat.isSymbolicLink()) throw new Error('Public asset must be a regular file: ' + name);
    const bytes = await readFile(from), sha256 = hash(bytes);
    if (expectedHash && sha256 !== expectedHash) throw new Error('Template differs from approved manifest: ' + name);
    await mkdir(resolve(destination, name, '..'), { recursive: true });
    await copyFile(from, join(destination, name));
    files.push({ path: name, bytes: bytes.length, sha256 });
  }
  for (const entry of await readdir(source, { withFileTypes: true })) {
    if (entry.isFile() && /\.(html|js|css)$/i.test(entry.name)) await copy(entry.name);
    if (entry.isSymbolicLink()) throw new Error('Symlink in public Web root: ' + entry.name);
  }
  async function assets(folder) {
    for (const entry of await readdir(join(source, folder), { withFileTypes: true })) {
      const name = folder + '/' + entry.name;
      if (entry.isDirectory() && !entry.name.startsWith('.')) await assets(name);
      else if (entry.isFile() && publicAssetTypes.has(extname(entry.name).toLowerCase())) await copy(name);
      else throw new Error('Unexpected resource in public assets: ' + name);
    }
  }
  await assets('assets');
  const manifest = JSON.parse(await readFile(join(source, 'templates/manifest.json'), 'utf8'));
  const names = new Set();
  for (const template of manifest.templates) {
    if (!/^[a-f0-9]{64}$/.test(template.sha256)) throw new Error('Missing approved template hash');
    for (const name of [template.file, ...(template.aliases || [])]) {
      if (!/^[^/\\]+\.docx$/.test(name) || names.has(name)) throw new Error('Invalid or duplicate template name');
      names.add(name);
      await copy('templates/' + name, template.sha256);
    }
  }
  await copy('templates/manifest.json');
  return files.sort((a, b) => a.path.localeCompare(b.path));
}

export function requireWorkspaceChild(path) {
  const resolved = resolve(path), rel = relative(projectRoot, resolved);
  if (!rel || rel.startsWith('..') || resolve(projectRoot, rel) !== resolved) throw new Error('Output must be inside project workspace');
  return resolved;
}
