const assert = require('node:assert/strict');
const fs = require('node:fs'), path = require('node:path'), http = require('node:http');
const { chromium } = require('../node_modules/playwright');
const root = path.resolve(__dirname, '..');
const server = http.createServer((req,res) => {
  const target = path.resolve(root, '.' + new URL(req.url,'http://localhost').pathname);
  if (!target.startsWith(root + path.sep)) return res.writeHead(403).end();
  fs.readFile(target,(err,data) => { if (err) return res.writeHead(404).end(); res.setHeader('Content-Type', {'.html':'text/html','.js':'application/javascript','.css':'text/css'}[path.extname(target)] || 'application/octet-stream'); res.end(data); });
});
let browser, passed = 0;
const check = (condition,name) => { assert.ok(condition,name); passed++; console.log('PASS ' + name); };
(async () => {
  await new Promise(resolve => server.listen(0,'127.0.0.1',resolve));
  const base = 'http://127.0.0.1:' + server.address().port;
  browser = await chromium.launch({channel:'msedge',headless:true});
  const context = await browser.newContext({viewport:{width:1366,height:1000}});
  let user = {maNguoiDung:100,hoTen:'Tác giả thử',email:'author@example.test',vaiTros:['Tác giả']};
  let readonly = true, contactFail = true, draft = null, saved = [], posts = [], proofState = 'Pending';
  await context.addInitScript(() => { localStorage.setItem('journal_token','test-token'); });
  await context.route('**/*', async route => {
    const req=route.request(), url=new URL(req.url()), json = (data,status=200) => route.fulfill({status,contentType:'application/json',body:JSON.stringify(data)});
    if (url.pathname.includes('/api/')) {
      const endpoint = url.pathname.split('/api/')[1];
      if (endpoint === 'auth/profile') return json(user);
      if (endpoint === 'chuyennganh') return json([{maChuyenNganh:1,tenChuyenNganh:'Công nghệ thông tin'}]);
      if (endpoint === 'workflows/files/legacy-consent') return route.fulfill({contentType:'application/pdf',body:'%PDF-1.4\n%%EOF'});
      if (endpoint === 'workflows/submission-draft') {
        if (req.method()==='GET') return json(draft);
        saved.push(req.postDataBuffer().toString()); return json({id:'11111111-1111-1111-1111-111111111111',version:'version-2'});
      }
      if (endpoint==='workflows/contact') { posts.push(req.postDataJSON()); return contactFail ? json({message:'Máy chủ chưa lưu được yêu cầu.'},503) : json({id:'contact-123',success:true}); }
      if (endpoint==='workflows/password-reset/request') return json({id:'22222222-2222-2222-2222-222222222222',message:'Nếu email tồn tại, mã sẽ được gửi.'});
      if (endpoint==='workflows/password-reset/confirm') { posts.push(req.postDataJSON()); return json({success:req.postDataJSON().code==='123456'}); }
      if (endpoint==='baibao/7') return json({tieuDe:'Bản thảo kiểm thử hiển thị đầy đủ tên bài'});
      if (endpoint==='workflows/article/7') return json({maBaiBao:7,trangThai:'Đang chế bản',readOnly:readonly,files:[],records:[{id:'proof-7',kind:'Proof',state:proofState,updatedUtc:'2026-10-01T05:30:00',data:{Deadline:'2026-10-29T12:28:15',Instructions:'Kiểm tra PDF và xác nhận nội dung.',Note:'<img src=x onerror=window.injected=true>'}}]});
      if (endpoint==='workflows/proof/proof-7/review') { posts.push(req.postDataJSON()); proofState=req.postDataJSON().approve?'Approved':'ChangesRequested'; return json({success:true}); }
      if (endpoint==='workflows/inbox/page') return json({items:[], total:0, page:1, pageSize:20});
      if (endpoint==='desktop-editorial/metrics') return json({tongBaiBao:30,dangPhanBien:12,canChinhSua:5,daXuatBan:8});
      if (endpoint==='workflows/article/7/author-responses') return json([{responseFileId:70,name:'Phieu.docx',sourceReviewRound:1,revisionRound:2,releasedToRounds:[]}]);
      if (endpoint==='workflows/article/7/author-responses/release') { posts.push(req.postDataBuffer().toString()); return json({success:true}); }
      if (endpoint==='baibao/submit') { posts.push(req.postDataBuffer().toString()); return json({success:true,maDinhDanh:'QA-100'}); }
      return json({message:'Not found'},404);
    }
    if (url.hostname === '127.0.0.1') return route.continue();
    return route.abort();
  });
  const page=await context.newPage(), errors=[]; page.on('pageerror',e=>errors.push(e.message));
  await page.goto(base+'/contact.html');
  await page.locator('#contact-name').fill('Người kiểm thử'); await page.locator('#contact-email').fill('tester@example.test'); await page.locator('#contact-message').fill('Hỏi về hồ sơ kiểm thử.');
  await page.locator('.btn-submit-contact').click(); await page.waitForFunction(()=>!document.querySelector('.btn-submit-contact').disabled);
  check(await page.locator('#contact-message').inputValue()==='Hỏi về hồ sơ kiểm thử.','Rejected contact preserves form instead of claiming success');
  contactFail=false; await page.locator('.btn-submit-contact').click(); await page.waitForFunction(()=>document.querySelector('#contact-message').value==='');
  check(posts.length===2 && posts[1].message==='Hỏi về hồ sơ kiểm thử.','Contact success follows actual API receipt');
  await page.goto(base+'/forgot-password.html'); await page.locator('#email').fill('tester@example.test'); await page.locator('#reset-request button').click(); await page.locator('#code').waitFor();
  await page.locator('#code').fill('123456'); await page.locator('#password').fill('NewTest#123'); await page.locator('#repeat').fill('Mismatch#123'); await page.locator('#reset-confirm button[type="submit"], #reset-confirm button:not([type])').first().click();
  check((await page.locator('#status').innerText()).includes('chưa trùng'),'Reset rejects mismatched passwords locally');
  await page.locator('#repeat').fill('NewTest#123'); await page.locator('#reset-confirm button:not([type])').click(); await page.waitForFunction(()=>document.querySelector('#reset-confirm').hidden);
  check(await page.evaluate(()=>!localStorage.getItem('journal_token')),'Reset clears old login session on success');
  await page.evaluate(()=>localStorage.setItem('journal_token','test-token'));
  await page.goto(base+'/article-workflow.html?id=7'); await page.waitForFunction(()=>document.querySelector('#summary').textContent.includes('Chỉ xem hồ sơ này'));
  check(await page.locator('#proof-form').isHidden() && await page.locator('#withdrawal').isHidden(),'Coauthor has read-only proof and withdrawal access');
  check(await page.evaluate(()=>!window.injected),'Workflow notes render as text and cannot inject HTML');
  check((await page.locator('#summary').innerText()).includes('Bản thảo kiểm thử hiển thị đầy đủ tên bài'), 'Workflow shows the manuscript title from authenticated detail');
  check((await page.locator('#proof-details').innerText()).includes('12:28:15') && (await page.locator('#proof-details').innerText()).includes('Kiểm tra PDF'), 'Proof displays Vietnam deadline without shifting and the editor instructions');
  check((await page.locator('#records').innerText()).includes('12:30:00'), 'Timezone-free UTC history is converted to Vietnam time once');
  readonly=false; await page.reload(); await page.locator('#proof-form').waitFor(); await page.locator('#proof-note').fill('Cần sửa lỗi căn lề.'); await page.locator('button[value="correct"]').click(); await page.waitForFunction(()=>document.querySelector('#proof-form').hidden);
  check(posts.at(-1).approve===false && posts.at(-1).note==='Cần sửa lỗi căn lề.','Author proof correction calls the owned-proof API');
  user.vaiTros=['Tổng biên tập']; await page.goto(base+'/editorial-workflow.html'); await page.waitForURL('**/profile.html');
  check(page.url().includes('profile.html'),'Editor-in-chief is redirected from editorial web page to profile');
  user.vaiTros=['Ban biên tập']; await page.goto(base+'/editorial-workflow.html'); await page.locator('#staff-work').waitFor();
  check(await page.locator('#final-work').isHidden(),'Editorial staff cannot see final publication controls');
  user.vaiTros=['Tác giả'];
  await page.goto(base+'/submit-paper.html'); await page.waitForFunction(()=>window.submissionDraft?.id);
  check(await page.locator('.submission-header h1').innerText()==='Gửi bản thảo','New submission has a Vietnamese action heading');
  check(await page.locator('.submission-back-link').getAttribute('href')==='author.html','New submission returns to Author Console');
  await page.evaluate(()=>{ document.querySelector('#title-en').value='Sustainable garden ecotourism in Da Lat'; renderStep5Review(); });
  check((await page.locator('#rv-title-en').textContent())==='Sustainable garden ecotourism in Da Lat', 'Review step shows the entered English title');
  check(await page.locator('#bm02-card').count()===0 && await page.locator('a[href*="BM02"]').count()===0,'New submission has no separate consent upload card or template link');
  const beforeConsent=posts.length; await page.evaluate(()=>handleFinalSubmit());
  check(posts.length===beforeConsent && await page.locator('#final-agree-check').isChecked()===false,'Online consent still blocks submission until explicitly accepted');
  const consolePreviewDir=path.resolve(root,'../output/role-console-split-20261015');fs.mkdirSync(consolePreviewDir,{recursive:true});
  await page.screenshot({path:path.join(consolePreviewDir,'submission-console-preview.png')});
  await page.evaluate(()=>{ document.querySelector('#title-vi').value='Bản thảo kiểm thử'; saveDraftToStorage(); });
  await page.waitForFunction(()=>document.querySelector('#draft-status').textContent.includes('đã lưu'));
  check(saved.at(-1).includes('Bản thảo kiểm thử'),'Submission draft saves text to the server');
  check(await page.evaluate(()=>submissionDraft.id!==submissionDraft.draftId),'Draft and submission use different request identifiers');
  check(await page.evaluate(()=>!localStorage.getItem('jst_submission_draft') && !!localStorage.getItem('jst_submission_draft:100')),'Draft fallback is scoped to the authenticated account');
  check(!saved.at(-1).includes('name="Bm02"') && !saved.at(-1).includes('name="ReplaceBm02"'),'New drafts do not create or require separate consent attachments');
  draft={id:'11111111-1111-1111-1111-111111111111',version:'legacy-version',payload:JSON.stringify({submissionId:'22222222-2222-2222-2222-222222222222',titleVi:'Bản nháp cũ'}),files:[{id:'legacy-consent',kind:'BM02',name:'tai-lieu-cu.pdf'}]};
  await page.reload(); await page.waitForFunction(()=>document.querySelector('#bm02-input').files.length===1);
  await page.waitForFunction(()=>document.querySelector('#attachments-table').textContent.includes('Tài liệu từ bản nháp cũ'));
  check((await page.locator('#attachments-table').innerText()).includes('tai-lieu-cu.pdf') && await page.locator('#bm02-card').count()===0,'Existing draft attachment remains available with a neutral description');
  await page.evaluate(()=>saveDraftToStorage()); await page.waitForFunction(()=>document.querySelector('#draft-status').textContent.includes('đã lưu'));
  check(!saved.at(-1).includes('name="ReplaceBm02"'),'Saving a restored draft does not silently remove its historical attachment');
  user.vaiTros=['Ban biên tập']; await page.goto(base+'/editorial-workflow.html'); await page.locator('#staff-work').waitFor();
  await page.fill('#response-article','7'); await page.click('#response-load');
  await page.waitForFunction(()=>document.querySelector('#response-original').value==='70');
  check(await page.inputValue('#response-source')==='1' && await page.inputValue('#response-target')==='2', 'Editorial response links source review round separately from next review round');
  await page.locator('#response-pdf').setInputFiles({name:'anonymous.pdf',mimeType:'application/pdf',buffer:Buffer.from('%PDF-1.4\n%%EOF')});
  const beforeRelease=posts.length; await page.locator('#release-author-response button[type=submit]').click();
  check(posts.length===beforeRelease, 'Response cannot be released without explicit anonymity confirmation');
  await page.check('#response-anonymous'); await page.locator('#release-author-response button[type=submit]').click();
  await page.waitForFunction(()=>document.body.innerText.includes('Đã duyệt PDF'));
  check(posts.at(-1).includes('name="SourceReviewRound"') && posts.at(-1).includes('name="AnonymousFile"') && posts.at(-1).includes('name="TargetReviewRound"'), 'Approval sends anonymous PDF and both round identifiers');
  await page.locator('#release-author-response').scrollIntoViewIfNeeded();
  await page.screenshot({path:path.resolve(root,'../scratch/template-review-20261016/editorial-response.png')});
  await page.fill('#response-article','8');
  check(await page.inputValue('#response-original')==='' && await page.locator('#release-author-response button[type=submit]').isDisabled(), 'Changing article clears stale response selection before release');
  for (const file of ['forgot-password.html','article-workflow.html?id=7','editorial-workflow.html']) {
    if (file==='editorial-workflow.html') user.vaiTros=['Ban biên tập'];
    await page.goto(base+'/'+file);
    if (file==='editorial-workflow.html') await page.locator('#staff-work').waitFor();
    for (const width of [320,375,414,768,1024]) { await page.setViewportSize({width,height:1000}); check(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth+1),`${file} fits ${width}px`); }
  }
  check(errors.length===0,'Workflow pages produce no JavaScript errors: '+errors.join(';'));
  console.log(JSON.stringify({passed}));
})().catch(e=>{ console.error(e); process.exitCode=1; }).finally(async()=>{if(browser)await browser.close();await new Promise(resolve=>server.close(resolve));});
