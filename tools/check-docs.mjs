#!/usr/bin/env node
// Check the current guides. Historical design documents are not build prerequisites.
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const guides = ['README.md','docs/README.md','docs/v3/play.md','docs/v3/README.md',
  'docs/v3/online.md','docs/v3/distribution.md','docs/evidence/README.md'];
for (const file of readdirSync(join(root,'docs/v3'))) {
  if (file.endsWith('.md') && !guides.includes('docs/v3/'+file)) guides.push('docs/v3/'+file);
}
let errors = 0;
for (const guide of guides) {
  const file = join(root,guide);
  for (const [,link] of readFileSync(file,'utf8').matchAll(/\]\(([^)\s]+)\)/g)) {
    if (/^(https?:|mailto:|#)/.test(link)) continue;
    if (!existsSync(resolve(dirname(file),decodeURIComponent(link.split('#')[0])))) {
      console.error(guide, 'missing link', link);
      errors++;
    }
  }
}
console.log('Guides:', guides.length, 'broken links:', errors);
process.exitCode = errors ? 1 : 0;
