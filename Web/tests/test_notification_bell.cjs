const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),http=require('node:http');
const {chromium}=require('../node_modules/playwright');
const source=fs.readFileSync(path.join(__dirname,'../journal-interactions.js'),'utf8');
const server=http.createServer((req,res)=>{res.setHeader('Content-Type','text/html; charset=utf-8');res.end('<!doctype html><style>.user-dropdown-menu,.notification-dropdown-menu{display:none}.show{display:block}</style><div class="auth-links"></div>');});
let browser,base,passed=0;const pending=[],calls=[],errors=[];
const user={isLoggedIn:true,maNguoiDung:11,hoTen:'Nguyễn Hoàng Minh Phương',email:'isolated@example.invalid',vaiTros:['Tác giả','Chuyên gia phản biện']};
let holdScope=null,holdCount=false,holdRead=false,holdMark=false,unread=3;
const check=(value,name)=>{assert.ok(value,name);passed++;console.log('PASS '+name);};
async function waitPending(kind){const end=Date.now()+10000;while(Date.now()<end){const i=pending.findIndex(p=>p.kind===kind);if(i>=0)return pending.splice(i,1)[0];await new Promise(r=>setTimeout(r,20));}throw new Error('No deferred request: '+kind);}
(async()=>{
 await new Promise(r=>server.listen(0,'127.0.0.1',r));base='http://127.0.0.1:'+server.address().port;
 browser=await chromium.launch({channel:'msedge',headless:true});const page=await browser.newPage();
 page.on('pageerror',e=>errors.push(e.message));
 await page.route('**/api/**',async route=>{
  const req=route.request(),url=new URL(req.url()),p=url.pathname,scope=url.searchParams.get('scope');
  calls.push({p,scope,method:req.method(),auth:req.headers().authorization});
  const json=data=>route.fulfill({json:data});
  if(p.endsWith('/unread-count')){if(holdCount){holdCount=false;pending.push({kind:'count',json});return;}return json({totalUnread:unread,authorUnread:unread?1:0,reviewerUnread:unread?2:0});}
  if(p.endsWith('/mark-all-read')){if(holdMark){holdMark=false;pending.push({kind:'mark',json});return;}unread=0;return json({success:true});}
  if(/\/notification\/\d+\/read$/.test(p)){if(holdRead){holdRead=false;pending.push({kind:'read',json});return;}return json({success:true});}
  if(p.endsWith('/notification')){
   if(scope===holdScope){holdScope=null;pending.push({kind:'list',json});return;}
   const names={TatCa:'Tất cả nhiệm vụ',TacGia:'Tác giả sửa bài',PhanBien:'Lời mời phản biện'};
   return json([{maThongBao:7,tieuDe:names[scope],noiDung:'Nội dung <img src=x onerror=alert(1)>',loaiSuKien:scope==='TacGia'?'NhanXetPhanBien':'LoiMoiPhanBien',daDoc:false,lienKetDieuHuong:'reviewer.html?assignmentId=7',thoiGianTuongDoi:'Vừa xong'}]);
  }
  throw new Error('Unexpected API request '+p);
 });
 await page.goto(base);await page.evaluate(user=>{localStorage.setItem('journal_token','token-a');localStorage.setItem('journal_user',JSON.stringify(user));window.HUIT_JOURNAL_API_URL=location.origin+'/api';},user);
 await page.addScriptTag({content:source});
 await page.waitForFunction(()=>document.getElementById('global-notification-badge')?.textContent==='3');
 check(await page.locator('#notif-tab-count-author').textContent()==='1'&&await page.locator('#notif-tab-count-reviewer').textContent()==='2','Unread counts render from authenticated mock API');
 await page.locator('#global-notification-bell-btn').click();await page.locator('.notification-item').waitFor();
 check((await page.locator('.notification-item-title').textContent())==='Tất cả nhiệm vụ','Bell opens current notifications');
 check(await page.locator('.notification-item-desc img').count()===0,'Notification text is escaped');
 await page.locator('[data-scope=TacGia]').click();await page.waitForFunction(()=>document.querySelector('.notification-item-title')?.textContent==='Tác giả sửa bài');
 check(calls.some(c=>c.scope==='TacGia'&&c.auth==='Bearer token-a'),'Author tab requests the correct authenticated scope');
 holdScope='TatCa';await page.locator('[data-scope=TatCa]').click();const staleScope=await waitPending('list');
 await page.locator('[data-scope=PhanBien]').click();await page.waitForFunction(()=>document.querySelector('.notification-item-title')?.textContent==='Lời mời phản biện');
 await staleScope.json([{maThongBao:8,tieuDe:'STALE_SCOPE'}]);await page.evaluate(()=>new Promise(r=>setTimeout(r,60)));
 check(!(await page.locator('#global-notification-list').textContent()).includes('STALE_SCOPE'),'Slow old tab cannot overwrite the selected notification scope');
 await page.evaluate(()=>renderAuthNavbar());await page.waitForFunction(()=>document.querySelector('.notification-item-title')?.textContent==='Lời mời phản biện');
 check(await page.locator('#global-notification-dropdown').evaluate(e=>e.classList.contains('show'))&&await page.locator('[data-scope=PhanBien]').evaluate(e=>e.classList.contains('active')),'Profile refresh preserves open notification menu and selected tab');
 await page.locator('#user-menu-trigger').click();await page.locator('#global-user-dropdown a[href="profile.html"]').focus();
 await page.evaluate(()=>{setCurrentUser({...getCurrentUser(),donVi:'Thông tin mới'});});
 check(await page.locator('#global-user-dropdown').evaluate(e=>e.classList.contains('show'))&&await page.locator('#global-user-dropdown a[href="profile.html"]').evaluate(e=>e===document.activeElement),'Same-account profile refresh preserves account menu and keyboard focus');
 await page.locator('#global-notification-bell-btn').click();await page.locator('.notification-item').waitFor();await page.locator('.notification-mark-all-btn').click();
 await page.waitForFunction(()=>document.getElementById('global-notification-badge').style.display==='none');
 check(calls.some(c=>c.p.endsWith('/mark-all-read')&&c.method==='PUT'),'Mark all uses authenticated PUT and refreshes counts');
 holdCount=true;await page.evaluate(()=>void pollNotificationUnreadCount());const staleCount=await waitPending('count');
 holdScope='TacGia';await page.evaluate(()=>switchNotificationTab('TacGia'));const staleAccount=await waitPending('list');
 await page.evaluate(user=>{localStorage.setItem('journal_token','token-b');setCurrentUser({...user,maNguoiDung:12,hoTen:'Tài khoản mới'});},user);
 await staleCount.json({totalUnread:99,authorUnread:99,reviewerUnread:0});await staleAccount.json([{maThongBao:9,tieuDe:'PRIVATE_OLD_ACCOUNT'}]);
 await page.evaluate(()=>new Promise(r=>setTimeout(r,60)));
 check(await page.locator('#global-notification-dropdown').evaluate(e=>!e.classList.contains('show'))&&!(await page.locator('#global-notification-list').textContent()).includes('PRIVATE_OLD_ACCOUNT')&&await page.locator('#global-notification-badge').textContent()!=='99','Switching account rejects old private notification content and unread counts');
 await page.locator('#global-notification-bell-btn').click();await page.locator('.notification-item').waitFor();holdRead=true;
 await page.locator('.notification-item').click();const staleRead=await waitPending('read');
 await page.evaluate(()=>localStorage.setItem('journal_token','token-c'));await staleRead.json({success:true});await page.evaluate(()=>new Promise(r=>setTimeout(r,60)));
 check(page.url()===base+'/','Notification clicked before account change cannot navigate the new session');
 holdMark=true;await page.evaluate(()=>{window.testToasts=[];window.showToast=t=>testToasts.push(t);void markAllNotificationsAsRead();});const staleMark=await waitPending('mark');
 await page.evaluate(()=>localStorage.setItem('journal_token','token-d'));await staleMark.json({success:true});await page.evaluate(()=>new Promise(r=>setTimeout(r,60)));
 check(await page.evaluate(()=>testToasts.length===0),'Old mark-all response cannot notify a new session');
 holdScope='TatCa';await page.evaluate(()=>switchNotificationTab('TatCa'));const unsafe=await waitPending('list');
 await unsafe.json([{maThongBao:10,tieuDe:'Unsafe',lienKetDieuHuong:"javascript:alert('x')"},{maThongBao:11,tieuDe:'External',lienKetDieuHuong:'https://example.invalid/login'},{maThongBao:12,tieuDe:'Quote',lienKetDieuHuong:"reviewer.html?note=';alert(1);//"}]);
 await page.waitForFunction(()=>document.querySelectorAll('.notification-item').length===3);
 check(await page.locator('.notification-item').nth(0).getAttribute('href')==='#'&&await page.locator('.notification-item').nth(1).getAttribute('href')==='#'&&await page.locator('.notification-item[onclick]').count()===0,'Unsafe and external links are blocked; notification markup has no inline JavaScript interpolation');
 holdScope='PhanBien';await page.evaluate(()=>switchNotificationTab('PhanBien'));const finalList=await waitPending('list');
 await finalList.json([{maThongBao:7,tieuDe:'Valid',lienKetDieuHuong:'reviewer.html?assignmentId=7'}]);
 await page.waitForFunction(()=>document.querySelector('.notification-item-title')?.textContent==='Valid');
 await page.locator('.notification-item').click();await page.waitForURL(/reviewer\.html\?assignmentId=7$/);
 check(calls.some(c=>c.p.endsWith('/notification/7/read')&&c.method==='PUT'),'Valid notification marks read and reaches the local assignment');
 check(errors.length===0,'No browser JavaScript errors: '+errors.join(';'));
 console.log(JSON.stringify({passed,scope:'isolated local HTML and mocked API; no real account or SQL'}));
})().catch(e=>{console.error(e);process.exitCode=1;}).finally(async()=>{for(const p of pending)await p.json([]).catch(()=>{});if(browser)await browser.close();server.close();});
