const assert = require('node:assert/strict'), vm = require('node:vm'), fs = require('node:fs'), path = require('node:path');
const source = fs.readFileSync(path.join(__dirname, '../journal-interactions.js'), 'utf8');
function storage(initial = {}) { const data = new Map(Object.entries(initial)); return { getItem:k=>data.get(k)??null, setItem:(k,v)=>data.set(k,String(v)), removeItem:k=>data.delete(k), clear:()=>data.clear() }; }
function fixture(response) {
  const localStorage=storage({journal_token:'old-token',journal_user:'{}'}), sessionStorage=storage(), calls=[], notices=[];
  const context=vm.createContext({localStorage,sessionStorage,URL,URLSearchParams,AbortController,setTimeout,clearTimeout,
    document:{readyState:'loading',addEventListener(){},querySelectorAll:()=>[]},
    window:{location:{hostname:'localhost',port:'5016',pathname:'/author.html',href:'/author.html'},addEventListener(){}},
    fetch:async(url,options)=>{calls.push({url,options});return response();}});
  vm.runInContext(source,context);
  context.showToast=(text)=>notices.push(text);context.renderAuthNavbar=()=>{};
  return {context,localStorage,sessionStorage,calls,notices,run:()=>vm.runInContext('handleUserLogout()',context)};
}
(async()=>{
  for(const status of [200,401,503]) {
    const f=fixture(async()=>({status,ok:status===200}));const result=await f.run();
    assert.equal(f.calls[0].url,'/api/auth/logout');assert.equal(f.calls[0].options.method,'POST');
    assert.equal(f.calls[0].options.headers.Authorization,'Bearer old-token');
    assert.equal(f.localStorage.getItem('journal_token'),null);assert.equal(f.context.window.location.href,'index.html');
    assert.equal(result.serverRevoked,status===200);assert.equal(f.notices.at(-1).includes('Chưa kết nối'),status===503);
    if(status===401)assert.match(f.notices.at(-1),/hết hiệu lực/);
  }
  const offline=fixture(async()=>{throw new Error('offline');});await offline.run();
  assert.equal(offline.localStorage.getItem('journal_token'),null);assert.match(offline.notices.at(-1),/Chưa kết nối/);
  let resolve;const slow=fixture(()=>new Promise(r=>resolve=r));const first=slow.run(),second=slow.run();
  assert.equal(first,second);assert.equal(slow.calls.length,1);
  slow.localStorage.setItem('journal_token','new-session');resolve({ok:true,status:200});await first;
  assert.equal(slow.localStorage.getItem('journal_token'),'new-session');assert.equal(slow.context.window.location.href,'/author.html');
  let profileResolve;const stale=fixture(()=>new Promise(r=>profileResolve=r));
  const request=vm.runInContext('apiGetProfile()',stale.context);stale.localStorage.setItem('journal_token','new-session');
  profileResolve({status:401,ok:false});await request;assert.equal(stale.localStorage.getItem('journal_token'),'new-session');
  console.log('PASS logout: authenticated server revocation, expired token, offline/503 honesty, duplicate clicks, concurrent login and stale-profile protection');
})().catch(e=>{console.error(e);process.exitCode=1;});
