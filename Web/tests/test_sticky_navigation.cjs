const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),http=require('node:http');
const {chromium}=require('../node_modules/playwright');
const root=path.resolve(__dirname,'..'),out=path.resolve(root,'../scratch/sticky-navigation-20261016');fs.mkdirSync(out,{recursive:true});
const server=http.createServer((req,res)=>{const f=path.resolve(root,'.'+decodeURIComponent(new URL(req.url,'http://localhost').pathname));if(!f.startsWith(root+path.sep))return res.writeHead(403).end();fs.readFile(f,(e,d)=>{if(e)return res.writeHead(404).end();res.setHeader('Content-Type',({'.html':'text/html','.css':'text/css','.js':'application/javascript','.svg':'image/svg+xml'})[path.extname(f)]||'application/octet-stream');res.end(d);});});
const profile={maNguoiDung:11,hoTen:'Đặng Thành Thi Nguyễn Minh Hoàng',email:'sticky@example.test',vaiTros:['Tác giả','Chuyên gia phản biện'],donVi:'Trường Đại học Công Thương',hocVi:'Tiến sĩ'};
const article={maBaiBao:7,maDinhDanh:'QA-7',tieuDe:'Kiểm thử thanh điều hướng khi theo dõi bản thảo khoa học',chuyenNganh:'Công nghệ thông tin',trangThai:'Chờ chỉnh sửa',coTheNopLai:true,ngayGui:'2026-10-01T10:00:00',nhanXetPhanBien:'Vui lòng bổ sung kết quả thực nghiệm và nộp phiếu phản hồi.',soDongTacGia:1};
let browser,base,passed=0;const check=(ok,name)=>{assert.ok(ok,name);console.log('PASS '+name);passed++;};
async function newPage(user=profile){
 const ctx=await browser.newContext({viewport:{width:1366,height:900}}),page=await ctx.newPage(),errors=[],calls=[];let unread=3;
 page.on('pageerror',e=>errors.push(e.message));
 await page.addInitScript(({user,base})=>{if(!localStorage.getItem('sticky-test-initialized')){if(user){localStorage.setItem('journal_token','sticky-test-token');localStorage.setItem('journal_user',JSON.stringify(user));}localStorage.setItem('sticky-test-initialized','1');}localStorage.setItem('huit_api_url',base+'/api');},{user,base});
 await page.route('**/api/**',r=>{const u=new URL(r.request().url()),p=u.pathname;calls.push({p,method:r.request().method(),auth:r.request().headers().authorization,scope:u.searchParams.get('scope')});const json=(data,status=200)=>r.fulfill({status,json:data});
  if(p.endsWith('/auth/profile'))return json(user||{},user?200:401);
  if(p.endsWith('/baibao/my-submissions/page')){
    const page=Number(u.searchParams.get('page')),published=u.searchParams.get('view')==='published';
    const rows=Array.from({length:17},(_,i)=>({...article,maBaiBao:7+i,maDinhDanh:'QA-'+(7+i)}));
    return json({items:published?[]:rows.slice((page-1)*10,page*10),total:published?0:17,page:published?1:page,pageSize:10,summary:{total:17,progress:17,published:0,revising:17,reviewing:0}});
  }
  if(p.endsWith('/chuyennganh'))return json([{maChuyenNganh:1,tenChuyenNganh:'Công nghệ thông tin',tongSoBaiBao:2}]);
  if(p.endsWith('/baibao/my-submissions'))return json(Array.from({length:8},(_,i)=>({...article,maBaiBao:7+i,maDinhDanh:'QA-'+(7+i)})));
  if(p.endsWith('/phanbien/my-assignments'))return json([]);
  if(p.endsWith('/phanbien/my-assignments/page'))return json({items:[],total:0,page:1,pageSize:8,summary:{active:0,due:0,overdue:0,done:0}});
  if(p.endsWith('/workflows/submission-draft'))return json(null);
  if(p.endsWith('/notification/unread-count'))return json({totalUnread:unread,authorUnread:unread?1:0,reviewerUnread:unread?2:0});
  if(p.endsWith('/notification/mark-all-read')){unread=0;return json({success:true});}
  if(/\/notification\/\d+\/read$/.test(p))return json({success:true});
  if(p.endsWith('/notification'))return json([{maThongBao:1,tieuDe:'Lời mời phản biện mới',noiDung:'Mở nhiệm vụ để phản hồi lời mời.',loaiSuKien:'LoiMoiPhanBien',daDoc:false,lienKetDieuHuong:'reviewer.html?assignmentId=1',thoiGianTuongDoi:'Vừa xong'}]);
  return json([]);
 });
 await page.route('https://fonts.googleapis.com/**',r=>r.fulfill({body:'',contentType:'text/css'}));
 return{page,ctx,errors,calls};
}
async function ready(page,url){await page.goto(base+url,{waitUntil:'domcontentloaded'});await page.waitForFunction(()=>document.querySelector('.huit-nav-shell')&&getComputedStyle(document.querySelector('.huit-nav-shell')).position==='sticky');await page.waitForTimeout(100);}
async function pinned(page){await page.evaluate(()=>window.scrollTo(0,850));await page.waitForFunction(()=>Math.abs(document.querySelector('.huit-nav-shell').getBoundingClientRect().top)<1);}
(async()=>{
 await new Promise(r=>server.listen(0,'127.0.0.1',r));base='http://127.0.0.1:'+server.address().port;browser=await chromium.launch({channel:'msedge',headless:true});
 const {page,ctx,errors,calls}=await newPage();await ready(page,'/author.html');await page.locator('.btn-action-revise').first().waitFor();
 const before=await page.evaluate(()=>{window.originalNav=document.querySelector('.navbar');return{top:originalNav.getBoundingClientRect().top,content:document.querySelector('#my-submissions-container').getBoundingClientRect().top+scrollY};});
 await pinned(page);
 check(before.top>50&&await page.locator('.masthead').evaluate(e=>e.getBoundingClientRect().bottom<=1),'Masthead scrolls away while the navigation row stays pinned');
 check(await page.evaluate(()=>originalNav===document.querySelector('.navbar')&&document.querySelectorAll('#user-menu-trigger').length===1),'Sticky navigation keeps the original DOM and a single account menu');
 check(Math.abs(await page.locator('#my-submissions-container').evaluate(e=>e.getBoundingClientRect().top+scrollY)-before.content)<1,'Pinning does not shift document content');
 for(const name of ['Giới thiệu','Quy trình - Biểu mẫu','Lĩnh vực khoa học']){
  const t=page.getByRole('button',{name,exact:true});await t.focus();await page.keyboard.press('ArrowDown');
  const id=await t.getAttribute('aria-controls');check(await page.locator('#'+id).isVisible()&&await t.getAttribute('aria-expanded')==='true',name+' opens by keyboard while pinned');
  check(await page.locator('#'+id+' a').first().evaluate(e=>document.elementFromPoint(e.getBoundingClientRect().left+10,e.getBoundingClientRect().top+10)?.closest('a')===e),name+' menu is clickable above page content');
  await page.keyboard.press('Escape');check(await t.getAttribute('aria-expanded')==='false'&&await t.evaluate(e=>e===document.activeElement),name+' Escape closes and restores focus');
 }
 await page.getByRole('button',{name:'Thông báo',exact:true}).click();await page.locator('.notification-item').waitFor();
 await page.locator('.notification-tab-btn[data-scope="PhanBien"]').click();
 check(calls.some(c=>c.p.endsWith('/notification')&&c.scope==='PhanBien'&&c.auth==='Bearer sticky-test-token'),'Notification filtering keeps its authenticated API request');
 await page.getByRole('button',{name:'Đánh dấu tất cả đã đọc'}).click();await page.waitForFunction(()=>document.querySelector('#global-notification-badge').style.display==='none');
 check(calls.some(c=>c.p.endsWith('/notification/mark-all-read')&&c.method==='PUT'),'Mark all notifications read still works');
 await page.keyboard.press('Escape');check(await page.locator('#global-notification-dropdown').isHidden(),'Escape closes notification popover');
 await page.getByRole('button',{name:'Menu tài khoản'}).click();
 check(await page.locator('#global-user-dropdown').isVisible(),'Account menu opens above content after scrolling');
 for(const href of ['profile.html','author.html','reviewer.html','change-password.html'])check(await page.locator(`#global-user-dropdown a[href="${href}"]`).count()===1,'Account destination preserved: '+href);
 await page.locator('#global-user-dropdown a[href="reviewer.html"]').click();await page.waitForURL(/reviewer\.html$/);check(await page.locator('#workspace').isVisible(),'Reviewer Console opens through the pinned account menu');
 await ready(page,'/author.html');await pinned(page);await page.locator('.btn-action-revise').first().click();await page.locator('#modal-revision.open').waitFor();
 check(await page.locator('#modal-revision').evaluate(e=>document.elementFromPoint(innerWidth/2,20)?.closest('#modal-revision')===e),'Author revision overlay stays above the sticky row');
 await page.evaluate(()=>closeRevisionDialog());await page.locator('.huit-nav-shell a[href="submit-paper.html"]').click();await page.waitForURL(/submit-paper\.html$/);check(await page.locator('#title-vi').count()===1,'Submit action opens the real submission form');
 await ready(page,'/guidelines.html#submission');await pinned(page);
 check(await page.locator('.guidelines-sidebar').evaluate(e=>e.getBoundingClientRect().top>=document.querySelector('.huit-nav-shell').getBoundingClientRect().bottom),'Guide sidebar remains below sticky navigation');
 for(const width of [320,375,414,768,1024,1366,1920]){
  await page.setViewportSize({width,height:900});await page.evaluate(()=>scrollTo(0,850));await page.waitForTimeout(130);
  check(await page.evaluate(()=>Math.abs(document.querySelector('.huit-nav-shell').getBoundingClientRect().top)<1&&document.documentElement.scrollWidth<=innerWidth+1),'Pinned row fits '+width+'px');
  check(await page.locator('.user-badge-name').evaluate(e=>{const range=document.createRange();range.selectNodeContents(e);const r=range.getBoundingClientRect();return r.left>=0&&r.right<=innerWidth+1&&getComputedStyle(e).textOverflow!=='ellipsis';}),'Full user name remains visible at '+width+'px');
  const toggle=page.getByRole('button',{name:'Quy trình - Biểu mẫu',exact:true});await toggle.focus();await page.keyboard.press('ArrowDown');
  check(await page.locator('#nav-guidelines-menu').evaluate(e=>{const r=e.getBoundingClientRect();return r.left>=0&&r.right<=innerWidth+1&&r.top>=0&&r.bottom<=innerHeight+1;}),'Navigation dropdown stays inside '+width+'px viewport');await page.keyboard.press('Escape');
  await page.getByRole('button',{name:'Menu tài khoản'}).click();check(await page.locator('#global-user-dropdown').evaluate(e=>{const r=e.getBoundingClientRect();return r.left>=0&&r.right<=innerWidth+1&&r.bottom<=innerHeight+1;}),'Account menu fits '+width+'px');await page.keyboard.press('Escape');
 }
 await page.setViewportSize({width:1920,height:1080});await pinned(page);await page.getByRole('button',{name:'Menu tài khoản'}).click();await page.screenshot({path:path.join(out,'sticky-account-desktop.png')});await page.keyboard.press('Escape');
 for(const width of [320,768,1024]){
  await page.setViewportSize({width,height:900});await page.evaluate(()=>scrollTo(0,0));await page.waitForTimeout(100);
  await page.getByRole('button',{name:'Menu tài khoản'}).click();
  check(await page.locator('#global-user-dropdown').evaluate(e=>{const r=e.getBoundingClientRect(),n=document.querySelector('.huit-nav-shell').getBoundingClientRect();return r.top>=n.bottom&&r.bottom<=innerHeight+1;}),'Unscrolled account popover follows actual navigation position at '+width+'px');
  await page.keyboard.press('Escape');
 }
 await page.setViewportSize({width:1366,height:900});await pinned(page);await page.getByRole('button',{name:'Thông báo',exact:true}).click();await page.locator('.notification-item').first().click();await page.waitForURL(/reviewer\.html\?assignmentId=1$/);
 check(calls.some(c=>c.p.endsWith('/notification/1/read')&&c.method==='PUT'),'Opening notification marks it read and reaches its original destination');
 await ready(page,'/guidelines.html#submission');await pinned(page);await page.getByRole('button',{name:'Menu tài khoản'}).click();await page.locator('#global-user-dropdown a[href="change-password.html"]').click();await page.waitForURL(/change-password\.html$/);check(await page.locator('.huit-nav-shell').count()===1,'Change password destination still loads its shared header');
 await ready(page,'/author.html');await page.locator('#author-pager-progress').waitFor();
 check(await page.locator('#my-submissions-container > article').count()===10,'Author Console loads only one bounded page');
 await page.locator('#author-pager-progress').getByRole('button',{name:'Trang sau'}).click();await page.waitForFunction(()=>document.getElementById('author-pager-progress').textContent.includes('Trang 2/2'));
 check(await page.locator('#my-submissions-container > article').count()===7 && (await page.locator('#metric-total').textContent()).trim()==='17','Next author page preserves global SQL summary');
 check(calls.some(c=>c.p.endsWith('/my-submissions/page'))&&!calls.some(c=>c.p.endsWith('/my-submissions')),'Author Console uses paged endpoint exclusively');
 await pinned(page);await page.getByRole('button',{name:'Menu tài khoản'}).click();await page.locator('#global-user-dropdown .logout').click();await page.waitForURL(/index\.html$/,{waitUntil:'commit'});
 check(await page.evaluate(()=>!localStorage.getItem('journal_token')),'Logout clears the session and returns to homepage');
 check(calls.some(c=>c.p.endsWith('/auth/logout')&&c.method==='POST'&&c.auth==='Bearer sticky-test-token'),'Logout revokes the server session with its original token');
 check(errors.length===0,'No JavaScript errors: '+errors.join(';'));await ctx.close();
 for(const roles of [null,['Tác giả'],['Chuyên gia phản biện'],['Tổng biên tập']]){
  const t=await newPage(roles?{...profile,vaiTros:roles}:null);await ready(t.page,'/guidelines.html#submission');await pinned(t.page);
  check(await t.page.locator('.huit-nav-shell a[href="submit-paper.html"]').count()===1,'Submit destination remains present for '+(roles?.join()||'guest'));
  if(!roles)check(await t.page.locator('.huit-nav-shell a[href="login.html"]').count()===1,'Guest login remains accessible');
  else {await t.page.getByRole('button',{name:'Menu tài khoản'}).click();check(await t.page.locator('#global-user-dropdown a[href="reviewer.html"]').count()===(roles.includes('Chuyên gia phản biện')?1:0),'Reviewer menu follows permissions for '+roles.join());}
  check(t.errors.length===0,'No page error for '+(roles?.join()||'guest'));await t.ctx.close();
 }
 const long=await newPage({...profile,hoTen:'Nguyễn Hoàng Minh Phương Đặng Trần Lê Quốc Bảo Thành Thiên Nguyễn Văn Khánh Hoàng Minh Anh'});
 await ready(long.page,'/guidelines.html#submission');
 for(const width of [1024,1366,1920]){
   await long.page.setViewportSize({width,height:900});await long.page.waitForTimeout(100);
   check(await long.page.locator('.user-badge-name').evaluate(e=>{const r=document.createRange();r.selectNodeContents(e);return [...r.getClientRects()].every(b=>b.left>=0&&b.right<=innerWidth)&&getComputedStyle(e).textOverflow!=='ellipsis';}),'Complete long Vietnamese name fits at '+width+'px');
 }
 await long.ctx.close();
 console.log(JSON.stringify({passed}));
})().catch(e=>{console.error(e);process.exitCode=1;}).finally(async()=>{if(browser)await browser.close();server.close();});
