import { spawn } from 'node:child_process';
import { mkdir, writeFile } from 'node:fs/promises';
import { join } from 'node:path';
import { projectRoot } from './web-assets.mjs';

const quick = process.argv.includes('--quick');
const suites = [
  'Web/tests/test_logout.cjs', 'Web/tests/test_online_api_fail_closed.cjs',
  'Web/tests/test_doi_publication.cjs', 'Web/tests/test_reviewer_score_validation.cjs',
  'scripts/test-web-package.mjs',
  ...quick ? [] : ['Web/tests/test_author_revision.cjs', 'Web/tests/test_reviewer_workspace.cjs',
    'Web/tests/test_editorial_workbench.cjs', 'Web/tests/test_workflow_forms.cjs',
    'Web/tests/test_guidelines_desktop.cjs', 'Web/tests/test_notification_bell.cjs',
    'Web/tests/test_sticky_navigation.cjs']
];
const output = join(projectRoot, 'scratch', 'web-acceptance-' + new Date().toISOString().replace(/[^0-9]/g,'').slice(0,14));
await mkdir(output,{recursive:true});
const results = [];
for (const file of suites) {
  const started=Date.now();let log='',timedOut=false;
  const result=await new Promise(resolve=>{
    const child=spawn(process.execPath,[join(projectRoot,file)],{cwd:projectRoot,env:{...process.env,PLAYWRIGHT_MODULE:join(projectRoot,'Web/node_modules/playwright')},windowsHide:true,stdio:['ignore','pipe','pipe']});
    child.stdout.on('data',b=>log+=b);child.stderr.on('data',b=>log+=b);
    const timer=setTimeout(()=>{timedOut=true;child.kill();},180000);
    child.on('error',e=>{log+=e.stack;});
    child.on('close',code=>{clearTimeout(timer);resolve({file,passed:code===0&&!timedOut,exitCode:code,timedOut,elapsedMs:Date.now()-started});});
  });
  await writeFile(join(output,file.replaceAll('/','_')+'.log'),log);
  results.push(result);console.log((result.passed?'PASS ':'FAIL ')+file+` (${result.elapsedMs}ms)`);
  await writeFile(join(output,'results.json'),JSON.stringify({scope:'isolated UI and pure rules; mocked API, no database writes or production',results},null,2));
}
console.log(`${results.filter(r=>r.passed).length}/${results.length} suites passed; ${output}`);
process.exitCode=results.every(r=>r.passed)?0:1;
